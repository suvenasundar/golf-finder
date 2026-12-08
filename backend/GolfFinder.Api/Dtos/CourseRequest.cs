using System.ComponentModel.DataAnnotations;
using GolfFinder.Api.Models;

namespace GolfFinder.Api.Dtos;

public class CourseRequest
{
    [Required, MinLength(3), MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;
    public Region Region { get; set; }

    [Range(1, 18)]
    public int Holes { get; set; }

    [Range(2, 100)]
    public int Par { get; set; }

    [Range(0.0, 5.0)]
    public double Rating { get; set; }

    [Required]
    public string Address { get; set; } = string.Empty;

    [Range(-90.0, 90.0)]
    public double Lat { get; set; }

    [Range(-180.0, 180.0)]
    public double Lng { get; set; }
}