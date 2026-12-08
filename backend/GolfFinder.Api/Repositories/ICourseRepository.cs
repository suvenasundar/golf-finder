using GolfFinder.Api.Models;

namespace GolfFinder.Api.Repositories;

public interface ICourseRepository
{
    IEnumerable<GolfCourse> GetAllCourses();
    GolfCourse? GetCourseById(int id);
    void AddCourse(GolfCourse course);
    void UpdateCourse(GolfCourse course);
    void DeleteCourse(int id);
}