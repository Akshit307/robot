using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Models;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/robot-commands")]
    [Authorize(Policy = "UserOnly")]
    public class RobotCommandsController : ControllerBase
    {
        private readonly IRobotCommandDataAccess _robotCommandsRepo;

        public RobotCommandsController(IRobotCommandDataAccess robotCommandsRepo)
        {
            _robotCommandsRepo = robotCommandsRepo;
        }

        [HttpGet]
        public IEnumerable<RobotCommand> GetAllRobotCommands()
        {
            return _robotCommandsRepo.GetRobotCommands();
        }

        [HttpGet("move")]
        public IEnumerable<RobotCommand> GetMoveCommandsOnly()
        {
            return _robotCommandsRepo.GetMoveCommands();
        }

        [HttpGet("{id}", Name = "GetRobotCommand")]
        public IActionResult GetRobotCommandById(int id)
        {
            var command = _robotCommandsRepo.GetRobotCommandById(id);
            if (command == null) return NotFound();
            return Ok(command);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult AddRobotCommand(RobotCommand newCommand)
        {
            if (newCommand == null) return BadRequest();
            if (_robotCommandsRepo.CommandNameExists(newCommand.Name)) return Conflict();
            newCommand.CreatedDate = DateTime.Now;
            newCommand.ModifiedDate = DateTime.Now;
            var created = _robotCommandsRepo.AddRobotCommand(newCommand);
            return CreatedAtRoute("GetRobotCommand", new { id = created!.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult UpdateRobotCommand(int id, RobotCommand updatedCommand)
        {
            if (updatedCommand == null) return BadRequest();
            var success = _robotCommandsRepo.UpdateRobotCommand(id, updatedCommand);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult DeleteRobotCommand(int id)
        {
            var success = _robotCommandsRepo.DeleteRobotCommand(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}