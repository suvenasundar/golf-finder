using Microsoft.AspNetCore.Mvc;
using GolfFinder.Api.Models;
using GolfFinder.Api.Dtos;
using GolfFinder.Api.Repositories;

namespace GolfFinder.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;

    public CoursesController(ICourseRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public ActionResult<IEnumerable<GolfCourse>> GetCourses()
    {
        return Ok(_repo.GetAllCourses());
    }

    [HttpGet("{id:int}")]
    public ActionResult<GolfCourse> GetCourseById(int id)
    {
        var course = _repo.GetCourseById(id);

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

        _repo.AddCourse(course);

        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateCourse(int id, CourseRequest request)
    {
        var existingCourse = _repo.GetCourseById(id);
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

        _repo.UpdateCourse(existingCourse);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteCourse(int id)
    {
        if (_repo.GetCourseById(id) == null)
        {
            return NotFound();
        }

        _repo.DeleteCourse(id);
        return NoContent();
    }
}
