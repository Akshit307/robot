using robot_controller_api.Models;
using Npgsql;

namespace robot_controller_api.Persistence;

public class MapRepository : IMapDataAccess, IRepository
{
    private IRepository _repo => this;

    public List<Map> GetMaps()
    {
        return _repo.ExecuteReader<Map>(@"SELECT id, columns, rows, ""Name"" AS name, description, createddate, modifieddate FROM map");
    }

    public List<Map> GetSquareMaps()
    {
        return _repo.ExecuteReader<Map>(@"SELECT id, columns, rows, ""Name"" AS name, description, createddate, modifieddate FROM map WHERE rows = columns AND rows > 0");
    }

    public Map? GetMapById(int id)
    {
        var sqlParams = new NpgsqlParameter[] { new("id", id) };
        return _repo.ExecuteReader<Map>(
            @"SELECT id, columns, rows, ""Name"" AS name, description, createddate, modifieddate FROM map WHERE id = @id",
            sqlParams).FirstOrDefault();
    }

    public Map? AddMap(Map newMap)
    {
        var sqlParams = new NpgsqlParameter[]
        {
            new("columns", newMap.Columns),
            new("rows", newMap.Rows),
            new("name", newMap.Name),
            new("description", newMap.Description ?? (object)DBNull.Value),
            new("createddate", newMap.CreatedDate),
            new("modifieddate", newMap.ModifiedDate)
        };
        var result = _repo.ExecuteReader<Map>(
            @"INSERT INTO map (columns, rows, ""Name"", description, createddate, modifieddate)
              VALUES (@columns, @rows, @name, @description, @createddate, @modifieddate)
              RETURNING id, columns, rows, ""Name"" AS name, description, createddate, modifieddate",
            sqlParams).FirstOrDefault();
        return result;
    }

    public bool UpdateMap(int id, Map updatedMap)
    {
        var sqlParams = new NpgsqlParameter[]
        {
            new("id", id),
            new("columns", updatedMap.Columns),
            new("rows", updatedMap.Rows),
            new("name", updatedMap.Name),
            new("description", updatedMap.Description ?? (object)DBNull.Value),
            new("modifieddate", DateTime.Now)
        };
        var result = _repo.ExecuteReader<Map>(
            @"UPDATE map SET columns = @columns, rows = @rows, ""Name"" = @name,
              description = @description, modifieddate = @modifieddate
              WHERE id = @id RETURNING id, columns, rows, ""Name"" AS name, description, createddate, modifieddate",
            sqlParams);
        return result.Count > 0;
    }

    public bool DeleteMap(int id)
    {
        var sqlParams = new NpgsqlParameter[] { new("id", id) };
        var result = _repo.ExecuteReader<Map>(
            @"DELETE FROM map WHERE id = @id RETURNING id, columns, rows, ""Name"" AS name, description, createddate, modifieddate",
            sqlParams);
        return result.Count > 0;
    }

    public bool MapNameExists(string name)
    {
        var sqlParams = new NpgsqlParameter[] { new("name", name) };
        var result = _repo.ExecuteReader<Map>(
            @"SELECT id, columns, rows, ""Name"" AS name, description, createddate, modifieddate FROM map WHERE ""Name"" = @name",
            sqlParams);
        return result.Count > 0;
    }
}
