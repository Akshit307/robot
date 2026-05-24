using Npgsql;
using robot_controller_api;

namespace robot_controller_api.Persistence;

public static class UserDataAccess
{
    private const string CONNECTION_STRING =
        "Host=localhost;Username=postgres;Password=postgres;Database=sit331";

    /// <summary>
    /// Maps a data reader row to a UserModel instance.
    /// </summary>
    private static UserModel MapUser(NpgsqlDataReader dr)
    {
        return new UserModel
        {
            Id          = (int)dr["id"],
            Email       = (string)dr["email"],
            FirstName   = (string)dr["firstname"],
            LastName    = (string)dr["lastname"],
            PasswordHash = (string)dr["passwordhash"],
            Description = dr["description"] as string,
            Role        = dr["role"] as string,
            CreatedDate  = (DateTime)dr["createddate"],
            ModifiedDate = (DateTime)dr["modifieddate"]
        };
    }

    /// <summary>
    /// Returns all users in the database.
    /// </summary>
    public static List<UserModel> GetUsers()
    {
        var users = new List<UserModel>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, email, firstname, lastname, passwordhash, description, role, createddate, modifieddate FROM \"user\"", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
            users.Add(MapUser(dr));
        return users;
    }

    /// <summary>
    /// Returns all users whose role is 'Admin'.
    /// </summary>
    public static List<UserModel> GetAdminUsers()
    {
        var users = new List<UserModel>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, email, firstname, lastname, passwordhash, description, role, createddate, modifieddate FROM \"user\" WHERE role = 'Admin'", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
            users.Add(MapUser(dr));
        return users;
    }

    /// <summary>
    /// Returns a single user by their ID, or null if not found.
    /// </summary>
    public static UserModel? GetUserById(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, email, firstname, lastname, passwordhash, description, role, createddate, modifieddate FROM \"user\" WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? MapUser(dr) : null;
    }

    /// <summary>
    /// Returns a single user by their email address, or null if not found.
    /// Used by the authentication handler to look up credentials.
    /// </summary>
    public static UserModel? GetUserByEmail(string email)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, email, firstname, lastname, passwordhash, description, role, createddate, modifieddate FROM \"user\" WHERE email = @email", conn);
        cmd.Parameters.AddWithValue("@email", email);
        using var dr = cmd.ExecuteReader();
        return dr.Read() ? MapUser(dr) : null;
    }

    /// <summary>
    /// Inserts a new user record and returns the created entity with its assigned ID.
    /// PasswordHash must already be hashed before calling this method.
    /// </summary>
    public static UserModel? AddUser(UserModel newUser)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"INSERT INTO ""user"" (email, firstname, lastname, passwordhash, description, role, createddate, modifieddate)
              VALUES (@email, @firstname, @lastname, @passwordhash, @description, @role, @createddate, @modifieddate)
              RETURNING id", conn);
        cmd.Parameters.AddWithValue("@email",        newUser.Email);
        cmd.Parameters.AddWithValue("@firstname",    newUser.FirstName);
        cmd.Parameters.AddWithValue("@lastname",     newUser.LastName);
        cmd.Parameters.AddWithValue("@passwordhash", newUser.PasswordHash);
        cmd.Parameters.AddWithValue("@description",  (object?)newUser.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@role",         (object?)newUser.Role ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@createddate",  newUser.CreatedDate);
        cmd.Parameters.AddWithValue("@modifieddate", newUser.ModifiedDate);
        var newId = (int)cmd.ExecuteScalar()!;
        newUser.Id = newId;
        return newUser;
    }

    /// <summary>
    /// Updates non-sensitive profile fields (name, description, role).
    /// Email and password changes are handled separately by PatchUser.
    /// </summary>
    public static bool UpdateUser(int id, UserModel updatedUser)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"UPDATE ""user""
              SET firstname = @firstname, lastname = @lastname,
                  description = @description, role = @role,
                  modifieddate = @modifieddate
              WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@firstname",    updatedUser.FirstName);
        cmd.Parameters.AddWithValue("@lastname",     updatedUser.LastName);
        cmd.Parameters.AddWithValue("@description",  (object?)updatedUser.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@role",         (object?)updatedUser.Role ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@modifieddate", DateTime.Now);
        cmd.Parameters.AddWithValue("@id",           id);
        return cmd.ExecuteNonQuery() > 0;
    }

    /// <summary>
    /// Updates the email and password hash for a user (PATCH operation).
    /// </summary>
    public static bool PatchUser(int id, string newEmail, string newPasswordHash)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"UPDATE ""user""
              SET email = @email, passwordhash = @passwordhash, modifieddate = @modifieddate
              WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@email",        newEmail);
        cmd.Parameters.AddWithValue("@passwordhash", newPasswordHash);
        cmd.Parameters.AddWithValue("@modifieddate", DateTime.Now);
        cmd.Parameters.AddWithValue("@id",           id);
        return cmd.ExecuteNonQuery() > 0;
    }

    /// <summary>
    /// Deletes a user by ID. Returns true if a row was deleted.
    /// </summary>
    public static bool DeleteUser(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM \"user\" WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    /// <summary>
    /// Checks whether an email address is already registered.
    /// </summary>
    public static bool EmailExists(string email)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM \"user\" WHERE email = @email", conn);
        cmd.Parameters.AddWithValue("@email", email);
        return (long)cmd.ExecuteScalar()! > 0;
    }
}
