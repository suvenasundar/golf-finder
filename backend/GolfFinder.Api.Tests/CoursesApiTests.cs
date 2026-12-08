using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GolfFinder.Api.Tests;

public class CoursesApiTests : IClassFixture<TestApiFactory>
{
    private readonly HttpClient _client;

    public CoursesApiTests(TestApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCourses_ReturnsSevenCourses()
    {
        var response = await _client.GetAsync("/courses");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var courses = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.Equal(7, courses!.Count);
    }

    [Fact]
    public async Task GetCourseById_Returns404_WhenMissing()
    {
        var response = await _client.GetAsync("/courses/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateCourse_Returns400_WhenInvalid()
    {
        var response = await _client.PostAsJsonAsync("/courses", new { name = "", lat = 500 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
