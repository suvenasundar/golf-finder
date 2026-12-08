using GolfFinder.Api.Models;
using GolfFinder.Api.Data;

namespace GolfFinder.Api.Repositories;

public class EfCourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;

    public EfCourseRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<GolfCourse> GetAllCourses()
    {
        return _context.GolfCourses.ToList();
    }

    public GolfCourse? GetCourseById(int id)
    {
        return _context.GolfCourses.Find(id);
    }

    public void AddCourse(GolfCourse course)
    {
        _context.GolfCourses.Add(course);
        _context.SaveChanges();
    }

    public void UpdateCourse(GolfCourse course)
    {
        _context.GolfCourses.Update(course);
        _context.SaveChanges();
    }

    public void DeleteCourse(int id)
    {
        var course = _context.GolfCourses.Find(id);
        if (course != null)
        {
            _context.GolfCourses.Remove(course);
            _context.SaveChanges();
        }
    }
}
