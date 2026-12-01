using System.ComponentModel.DataAnnotations;

namespace CommunityWeather.Models;

public static class PasswordRules
{
    public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$";
    public const string Message = "Use at least 8 characters with an uppercase letter, a lowercase letter and a number.";
}

public class RegisterViewModel
{
    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = "";

    [Required, RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    [Display(Name = "Send me email alerts for high-priority advisories")]
    public bool EmailAlerts { get; set; } = true;
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ProfileViewModel
{
    [Required, MaxLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    [Display(Name = "Send me email alerts for high-priority advisories")]
    public bool EmailAlerts { get; set; }
}

public class ForecastDay
{
    public DateTime Date { get; set; }
    public double MinTemp { get; set; }
    public double MaxTemp { get; set; }
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public double RainChancePercent { get; set; }
    public double RainMm { get; set; }
}

public class WeatherViewModel
{
    public bool Ok { get; set; }
    public bool IsCustomLocation { get; set; }
    public string? Error { get; set; }
    public string Location { get; set; } = "";
    public string Units { get; set; } = "metric";
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public double? RainLastHourMm { get; set; }
    public DateTime RetrievedAt { get; set; }
    public List<ForecastDay> Forecast { get; set; } = new();

    public string TempUnit => Units == "imperial" ? "°F" : Units == "standard" ? "K" : "°C";
    public string WindUnit => Units == "imperial" ? "mph" : "m/s";
}

public class HomeViewModel
{
    public WeatherViewModel Weather { get; set; } = new();
    public List<Advisory> Advisories { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public int Admins { get; set; }
    public int Residents { get; set; }
    public int Subscribers { get; set; }
    public int ActiveAdvisories { get; set; }
    public int Drafts { get; set; }
    public int EmailPending { get; set; }
    public int Locations { get; set; }
    public int Unmapped { get; set; }
    public int Guides { get; set; }
    public int PendingIncidents { get; set; }
    public int VerifiedIncidents { get; set; }
}

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required, RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message), DataType(DataType.Password), Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "The new passwords do not match."), Display(Name = "Confirm new password")]
    public string ConfirmNewPassword { get; set; } = "";
}

public class ResidentDashboardViewModel
{
    public string FullName { get; set; } = "";
    public bool EmailAlerts { get; set; }
    public DateTime MemberSince { get; set; }
    public WeatherViewModel Weather { get; set; } = new();
    public List<Advisory> Advisories { get; set; } = new();
    public int LocationCount { get; set; }
    public int MyReports { get; set; }
    public int MyPendingReports { get; set; }
    public List<IncidentReport> RecentReports { get; set; } = new();
}


public class IncidentFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a short title."),
     StringLength(150, MinimumLength = 5, ErrorMessage = "The title must be 5 to 150 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Choose a hazard type."), Display(Name = "Hazard type")]
    public string HazardType { get; set; } = "Flood";

    [Required(ErrorMessage = "Choose a severity.")]
    public string Severity { get; set; } = "Moderate";

    [Required(ErrorMessage = "Enter where it is happening."),
     StringLength(200, ErrorMessage = "The location must be 200 characters or fewer.")]
    public string Location { get; set; } = "";

    [Required(ErrorMessage = "Describe what you see."),
     StringLength(2000, MinimumLength = 15, ErrorMessage = "The description must be 15 to 2000 characters.")]
    public string Description { get; set; } = "";

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double? Longitude { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!Lookups.Hazards.Contains(HazardType))
            yield return new ValidationResult("Choose a hazard type from the list.", new[] { nameof(HazardType) });
        if (!Lookups.Severities.Contains(Severity))
            yield return new ValidationResult("Choose a severity from the list.", new[] { nameof(Severity) });
        if (Latitude.HasValue != Longitude.HasValue)
            yield return new ValidationResult("Enter both latitude and longitude, or leave both empty.",
                new[] { Latitude.HasValue ? nameof(Longitude) : nameof(Latitude) });
    }
}
