using robot_controller_api.Models;
using Npgsql;

namespace robot_controller_api.Persistence;

public class RobotCommandADO : IRobotCommandDataAccess
{
    private const string CONNECTION_STRING =
        "Host=localhost;Username=postgres;Password=postgres;Database=sit331";

    public List<RobotCommand> GetRobotCommands()
    {
        var robotCommands = new List<RobotCommand>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT * FROM robotcommand", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            var robotCommand = new RobotCommand(
                (int)dr["id"],
                (string)dr["Name"],
                (bool)dr["ismovecommand"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
            robotCommands.Add(robotCommand);
        }
        return robotCommands;
    }

    public List<RobotCommand> GetMoveCommands()
    {
        var robotCommands = new List<RobotCommand>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT * FROM robotcommand WHERE ismovecommand = true", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            var robotCommand = new RobotCommand(
                (int)dr["id"],
                (string)dr["Name"],
                (bool)dr["ismovecommand"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
            robotCommands.Add(robotCommand);
        }
        return robotCommands;
    }

    public RobotCommand? GetRobotCommandById(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT * FROM robotcommand WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            return new RobotCommand(
                (int)dr["id"],
                (string)dr["Name"],
                (bool)dr["ismovecommand"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
        }
        return null;
    }

    public RobotCommand? AddRobotCommand(RobotCommand newCommand)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"INSERT INTO robotcommand (""Name"", description, ismovecommand, createddate, modifieddate)
              VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate)
              RETURNING id", conn);
        cmd.Parameters.AddWithValue("@name", newCommand.Name);
        cmd.Parameters.AddWithValue("@description", (object?)newCommand.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ismovecommand", newCommand.IsMoveCommand);
        cmd.Parameters.AddWithValue("@createddate", newCommand.CreatedDate);
        cmd.Parameters.AddWithValue("@modifieddate", newCommand.ModifiedDate);
        var newId = (int)cmd.ExecuteScalar()!;
        newCommand.Id = newId;
        return newCommand;
    }

    public bool UpdateRobotCommand(int id, RobotCommand updatedCommand)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"UPDATE robotcommand SET ""Name"" = @name, description = @description,
              ismovecommand = @ismovecommand, modifieddate = @modifieddate
              WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@name", updatedCommand.Name);
        cmd.Parameters.AddWithValue("@description", (object?)updatedCommand.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ismovecommand", updatedCommand.IsMoveCommand);
        cmd.Parameters.AddWithValue("@modifieddate", DateTime.Now);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteRobotCommand(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM robotcommand WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool CommandNameExists(string name)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"SELECT COUNT(*) FROM robotcommand WHERE ""Name"" = @name", conn);
        cmd.Parameters.AddWithValue("@name", name);
        return (long)cmd.ExecuteScalar()! > 0;
    }
}
