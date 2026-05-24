
using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class RobotCommandEF : IRobotCommandDataAccess
{
    private readonly RobotContext _context;

    public RobotCommandEF(RobotContext context)
    {
        _context = context;
    }

    public List<RobotCommand> GetRobotCommands()
    {
        return _context.RobotCommand.ToList();
    }

    public List<RobotCommand> GetMoveCommands()
    {
        return _context.RobotCommand.Where(c => c.IsMoveCommand).ToList();
    }

    public RobotCommand? GetRobotCommandById(int id)
    {
        return _context.RobotCommand.FirstOrDefault(c => c.Id == id);
    }

    public RobotCommand? AddRobotCommand(RobotCommand newCommand)
    {
        _context.RobotCommand.Add(newCommand);
        _context.SaveChanges();
        return newCommand;
    }

    public bool UpdateRobotCommand(int id, RobotCommand updatedCommand)
    {
        var existing = _context.RobotCommand.FirstOrDefault(c => c.Id == id);
        if (existing == null) return false;

        existing.Name = updatedCommand.Name;
        existing.Description = updatedCommand.Description;
        existing.IsMoveCommand = updatedCommand.IsMoveCommand;
        existing.ModifiedDate = DateTime.Now;

        _context.SaveChanges();
        return true;
    }

    public bool DeleteRobotCommand(int id)
    {
        var existing = _context.RobotCommand.FirstOrDefault(c => c.Id == id);
        if (existing == null) return false;

        _context.RobotCommand.Remove(existing);
        _context.SaveChanges();
        return true;
    }

    public bool CommandNameExists(string name)
    {
        return _context.RobotCommand.Any(c => c.Name == name);
    }
}
