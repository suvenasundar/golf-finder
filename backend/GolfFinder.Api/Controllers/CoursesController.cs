using Microsoft.AspNetCore.Mvc;
using GolfFinder.Api.Models;   
using GolfFinder.Api.Dtos;
namespace GolfFinder.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CoursesController : ControllerBase
{
    private static readonly List<GolfCourse> Courses = new()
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

    [HttpGet]
    public ActionResult<IEnumerable<GolfCourse>> GetCourses()
    {
        return Ok(Courses);
    }

    [HttpGet("{id:int}")]
    public ActionResult<GolfCourse> GetCourseById(int id)
    {
        var course = Courses.FirstOrDefault(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    [HttpPost]
    public ActionResult<GolfCourse> CreateCourse(CourseRequest request)
    {   
        var course = new GolfCourse
        {
            Id = Courses.Max(c => c.Id) + 1,
            Name = request.Name,
            City = request.City,
            Region = request.Region,
            Holes = request.Holes,
            Par = request.Par,
            Rating = request.Rating,
            Address = request.Address,
            Lat = request.Lat,
            Lng = request.Lng
        };  
    
        Courses.Add(course);

        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateCourse(int id, CourseRequest request)
    {
        var existingCourse = Courses.FirstOrDefault(c => c.Id == id);
        if (existingCourse == null)
        {
            return NotFound();
        }
        existingCourse.Name = request.Name;
        existingCourse.City = request.City;
        existingCourse.Region = request.Region;
        existingCourse.Holes = request.Holes;
        existingCourse.Par = request.Par;
        existingCourse.Rating = request.Rating;
        existingCourse.Address = request.Address;
        existingCourse.Lat = request.Lat;
        existingCourse.Lng = request.Lng;

        return NoContent();
    
        
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteCourse(int id)
    {
        var course = Courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        Courses.Remove(course);
        return NoContent();
    }
}