namespace GolfFinder.Api.Models;

public class GolfCourse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Par { get; set; }
    public int Holes { get; set; }
    public Region Region { get; set; }
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Rating { get; set; }

    public double Lat{ get; set; }
    public double Lng { get; set; }
}
