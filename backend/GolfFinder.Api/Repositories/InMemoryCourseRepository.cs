using GolfFinder.Api.Models;

namespace GolfFinder.Api.Repositories;

public class InMemoryCourseRepository : ICourseRepository
{
    private readonly List<GolfCourse> _courses = new()
    {
        new GolfCourse
        {
            Id = 1,
            Name = "Lakeview Golf Club",
            City = "Northfield",
            Region = Region.North,
            Holes = 18,
            Par = 72,
            Rating = 4.6,
            Address = "12 Lakeview Road",
            Lat = 44.9778,
            Lng = -93.265
        },
        new GolfCourse
        {
            Id = 2,
            Name = "Green Hills Course",
            City = "Hillside",
            Region = Region.North,
            Holes = 9,
            Par = 36,
            Rating = 4.1,
            Address = "5 Hill Crest Lane",
            Lat = 45.0105,
            Lng = -93.4555
        },
        new GolfCourse
        {
            Id = 3,
            Name = "Sunrise Links",
            City = "Eastport",
            Region = Region.East,
            Holes = 18,
            Par = 71,
            Rating = 4.4,
            Address = "88 Sunrise Avenue",
            Lat = 40.7128,
            Lng = -73.9352
        },
        new GolfCourse
        {
            Id = 4,
            Name = "Old Oak Golf Club",
            City = "Westbrook",
            Region = Region.West,
            Holes = 18,
            Par = 70,
            Rating = 4.2,
            Address = "3 Oak Street",
            Lat = 37.7749,
            Lng = -122.4194
        },
        new GolfCourse
        {
            Id = 5,
            Name = "Coastal Dunes Course",
            City = "Southbay",
            Region = Region.South,
            Holes = 18,
            Par = 72,
            Rating = 4.8,
            Address = "1 Dune Drive",
            Lat = 25.7617,
            Lng = -80.1918
        },
        new GolfCourse
        {
            Id = 6,
            Name = "Maple Ridge Golf Club",
            City = "Westbrook",
            Region = Region.West,
            Holes = 9,
            Par = 35,
            Rating = 3.9,
            Address = "47 Maple Way",
            Lat = 37.8044,
            Lng = -122.2712
        },
        new GolfCourse
        {
            Id = 7,
            Name = "Palm Aire Country Club",
            City = "Palm Beach",
            Region = Region.South,
            Holes = 18,
            Par = 72,
            Rating = 4.0,
            Address = "3725 PGA Pkwy",
            Lat = 26.8084604,
            Lng = -82.6439128
        }
    };
    public IEnumerable<GolfCourse> GetAllCourses() => _courses;
    
    public GolfCourse? GetCourseById(int id) => _courses.FirstOrDefault(c => c.Id == id);
    
    public void AddCourse(GolfCourse course)
    {
        course.Id = _courses.Max(c => c.Id) + 1;
        _courses.Add(course);
    }

   public void UpdateCourse(GolfCourse course)
{
    var index = _courses.FindIndex(c => c.Id == course.Id);
    if (index >= 0)
    {
        _courses[index] = course;   // same position, new object
    }
}

    public void DeleteCourse(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course != null)
        {
            _courses.Remove(course);
        }
    }
}