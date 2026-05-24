using robot_controller_api.Models;
using Npgsql;

namespace robot_controller_api.Persistence;

public class RobotCommandRepository : IRobotCommandDataAccess, IRepository
{
    private IRepository _repo => this;

    public List<RobotCommand> GetRobotCommands()
    {
        return _repo.ExecuteReader<RobotCommand>(@"SELECT id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description FROM robotcommand");
    }

    public List<RobotCommand> GetMoveCommands()
    {
        return _repo.ExecuteReader<RobotCommand>(@"SELECT id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description FROM robotcommand WHERE ismovecommand = true");
    }

    public RobotCommand? GetRobotCommandById(int id)
    {
        var sqlParams = new NpgsqlParameter[] { new("id", id) };
        return _repo.ExecuteReader<RobotCommand>(
            @"SELECT id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description FROM robotcommand WHERE id = @id",
            sqlParams).FirstOrDefault();
    }

    public RobotCommand? AddRobotCommand(RobotCommand newCommand)
    {
        var sqlParams = new NpgsqlParameter[]
        {
            new("name", newCommand.Name),
            new("description", newCommand.Description ?? (object)DBNull.Value),
            new("ismovecommand", newCommand.IsMoveCommand),
            new("createddate", newCommand.CreatedDate),
            new("modifieddate", newCommand.ModifiedDate)
        };
        var result = _repo.ExecuteReader<RobotCommand>(
            @"INSERT INTO robotcommand (""Name"", description, ismovecommand, createddate, modifieddate)
              VALUES (@name, @description, @ismovecommand, @createddate, @modifieddate)
              RETURNING id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description",
            sqlParams).FirstOrDefault();
        return result;
    }

    public bool UpdateRobotCommand(int id, RobotCommand updatedCommand)
    {
        var sqlParams = new NpgsqlParameter[]
        {
            new("id", id),
            new("name", updatedCommand.Name),
            new("description", updatedCommand.Description ?? (object)DBNull.Value),
            new("ismovecommand", updatedCommand.IsMoveCommand),
            new("modifieddate", DateTime.Now)
        };
        var result = _repo.ExecuteReader<RobotCommand>(
            @"UPDATE robotcommand SET ""Name"" = @name, description = @description,
              ismovecommand = @ismovecommand, modifieddate = @modifieddate
              WHERE id = @id RETURNING id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description",
            sqlParams);
        return result.Count > 0;
    }

    public bool DeleteRobotCommand(int id)
    {
        var sqlParams = new NpgsqlParameter[] { new("id", id) };
        var result = _repo.ExecuteReader<RobotCommand>(
            "DELETE FROM robotcommand WHERE id = @id RETURNING id, \"Name\" AS name, ismovecommand, createddate, modifieddate, description",
            sqlParams);
        return result.Count > 0;
    }

    public bool CommandNameExists(string name)
    {
        var sqlParams = new NpgsqlParameter[] { new("name", name) };
        var result = _repo.ExecuteReader<RobotCommand>(
            @"SELECT id, ""Name"" AS name, ismovecommand, createddate, modifieddate, description FROM robotcommand WHERE ""Name"" = @name",
            sqlParams);
        return result.Count > 0;
    }
}
