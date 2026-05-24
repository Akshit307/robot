using robot_controller_api.Models;
namespace robot_controller_api.Persistence;

public interface IRobotCommandDataAccess
{
    List<RobotCommand> GetRobotCommands();
    List<RobotCommand> GetMoveCommands();
    RobotCommand? GetRobotCommandById(int id);
    RobotCommand? AddRobotCommand(RobotCommand newCommand);
    bool UpdateRobotCommand(int id, RobotCommand updatedCommand);
    bool DeleteRobotCommand(int id);
    bool CommandNameExists(string name);
}
