using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommunityWeather.Models;

/// <summary>A hazard or disaster incident reported by a resident and reviewed by an administrator.</summary>
public class IncidentReport
{
    public int Id { get; set; }

    /// <summary>The resident who filed the report (foreign key to Users).</summary>
    public int UserId { get; set; }
    public User? User { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = "";

    [Required, MaxLength(50)]
    public string HazardType { get; set; } = "Flood";

    [Required, MaxLength(10)]
    public string Severity { get; set; } = "Moderate"; // Low | Moderate | High

    [Required, MaxLength(200)]
    public string Location { get; set; } = "";

    [Required, Column(TypeName = "text")]
    public string Description { get; set; } = "";

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Required, MaxLength(12)]
    public string Status { get; set; } = "Pending"; // Pending | Verified | Resolved | Rejected

    [MaxLength(500)]
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public DateTime? ReviewedAt { get; set; }
}
