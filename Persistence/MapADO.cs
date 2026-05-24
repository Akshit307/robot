using robot_controller_api.Models;
using Npgsql;

namespace robot_controller_api.Persistence;

public class MapADO : IMapDataAccess
{
    private const string CONNECTION_STRING =
        "Host=localhost;Username=postgres;Password=postgres;Database=sit331";

    public List<Map> GetMaps()
    {
        var maps = new List<Map>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"SELECT id, columns, rows, ""Name"", description, createddate, modifieddate FROM map", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            var map = new Map(
                (int)dr["id"],
                (int)dr["columns"],
                (int)dr["rows"],
                (string)dr["Name"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
            maps.Add(map);
        }
        return maps;
    }

    public List<Map> GetSquareMaps()
    {
        var maps = new List<Map>();
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"SELECT id, columns, rows, ""Name"", description, createddate, modifieddate FROM map WHERE rows = columns AND rows > 0", conn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            var map = new Map(
                (int)dr["id"],
                (int)dr["columns"],
                (int)dr["rows"],
                (string)dr["Name"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
            maps.Add(map);
        }
        return maps;
    }

    public Map? GetMapById(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"SELECT id, columns, rows, ""Name"", description, createddate, modifieddate FROM map WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            return new Map(
                (int)dr["id"],
                (int)dr["columns"],
                (int)dr["rows"],
                (string)dr["Name"],
                (DateTime)dr["createddate"],
                (DateTime)dr["modifieddate"],
                dr["description"] as string
            );
        }
        return null;
    }

    public Map? AddMap(Map newMap)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"INSERT INTO map (columns, rows, ""Name"", description, createddate, modifieddate)
              VALUES (@columns, @rows, @name, @description, @createddate, @modifieddate)
              RETURNING id", conn);
        cmd.Parameters.AddWithValue("@columns", newMap.Columns);
        cmd.Parameters.AddWithValue("@rows", newMap.Rows);
        cmd.Parameters.AddWithValue("@name", newMap.Name);
        cmd.Parameters.AddWithValue("@description", (object?)newMap.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@createddate", newMap.CreatedDate);
        cmd.Parameters.AddWithValue("@modifieddate", newMap.ModifiedDate);
        var newId = (int)cmd.ExecuteScalar()!;
        newMap.Id = newId;
        return newMap;
    }

    public bool UpdateMap(int id, Map updatedMap)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            @"UPDATE map SET columns = @columns, rows = @rows, ""Name"" = @name,
              description = @description, modifieddate = @modifieddate
              WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@columns", updatedMap.Columns);
        cmd.Parameters.AddWithValue("@rows", updatedMap.Rows);
        cmd.Parameters.AddWithValue("@name", updatedMap.Name);
        cmd.Parameters.AddWithValue("@description", (object?)updatedMap.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@modifieddate", DateTime.Now);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteMap(int id)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM map WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool MapNameExists(string name)
    {
        using var conn = new NpgsqlConnection(CONNECTION_STRING);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"SELECT COUNT(*) FROM map WHERE ""Name"" = @name", conn);
        cmd.Parameters.AddWithValue("@name", name);
        return (long)cmd.ExecuteScalar()! > 0;
    }
}
