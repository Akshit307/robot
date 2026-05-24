
using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class MapEF : IMapDataAccess
{
    private readonly RobotContext _context;

    public MapEF(RobotContext context)
    {
        _context = context;
    }

    public List<Map> GetMaps()
    {
        return _context.Map.ToList();
    }

    public List<Map> GetSquareMaps()
    {
        return _context.Map.Where(m => m.Rows == m.Columns && m.Rows > 0).ToList();
    }

    public Map? GetMapById(int id)
    {
        return _context.Map.FirstOrDefault(m => m.Id == id);
    }

    public Map? AddMap(Map newMap)
    {
        _context.Map.Add(newMap);
        _context.SaveChanges();
        return newMap;
    }

    public bool UpdateMap(int id, Map updatedMap)
    {
        var existing = _context.Map.FirstOrDefault(m => m.Id == id);
        if (existing == null) return false;

        existing.Name = updatedMap.Name;
        existing.Description = updatedMap.Description;
        existing.Columns = updatedMap.Columns;
        existing.Rows = updatedMap.Rows;
        existing.ModifiedDate = DateTime.Now;

        _context.SaveChanges();
        return true;
    }

    public bool DeleteMap(int id)
    {
        var existing = _context.Map.FirstOrDefault(m => m.Id == id);
        if (existing == null) return false;

        _context.Map.Remove(existing);
        _context.SaveChanges();
        return true;
    }

    public bool MapNameExists(string name)
    {
        return _context.Map.Any(m => m.Name == name);
    }
}
