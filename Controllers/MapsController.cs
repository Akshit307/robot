using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Models;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/maps")]
    [Authorize(Policy = "UserOnly")]
    public class MapsController : ControllerBase
    {
        private readonly IMapDataAccess _mapsRepo;

        public MapsController(IMapDataAccess mapsRepo)
        {
            _mapsRepo = mapsRepo;
        }

        [HttpGet]
        public IEnumerable<Map> GetAllMaps()
        {
            return _mapsRepo.GetMaps();
        }

        [HttpGet("square")]
        public IEnumerable<Map> GetSquareMapsOnly()
        {
            return _mapsRepo.GetSquareMaps();
        }

        [HttpGet("{id}", Name = "GetMap")]
        public IActionResult GetMapById(int id)
        {
            var map = _mapsRepo.GetMapById(id);
            if (map == null) return NotFound();
            return Ok(map);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult AddMap(Map newMap)
        {
            if (newMap == null) return BadRequest();
            if (_mapsRepo.MapNameExists(newMap.Name)) return Conflict();
            newMap.CreatedDate = DateTime.Now;
            newMap.ModifiedDate = DateTime.Now;
            var created = _mapsRepo.AddMap(newMap);
            return CreatedAtRoute("GetMap", new { id = created!.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult UpdateMap(int id, Map updatedMap)
        {
            if (updatedMap == null) return BadRequest();
            var success = _mapsRepo.UpdateMap(id, updatedMap);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult DeleteMap(int id)
        {
            var success = _mapsRepo.DeleteMap(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}/{x}-{y}")]
        public IActionResult CheckCoordinate(int id, int x, int y)
        {
            if (x < 0 || y < 0) return BadRequest();
            var map = _mapsRepo.GetMapById(id);
            if (map == null) return NotFound();
            bool isOnMap = x < map.Columns && y < map.Rows;
            return Ok(isOnMap);
        }
    }
}