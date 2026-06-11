using Microsoft.AspNetCore.Identity;

namespace StudentPlanner.Models;

public class ApplicationUser : IdentityUser
{
    // Profile
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    public string AvatarUrl { get; set; } =
        "https://ui-avatars.com/api/?name=Student";

    // Preferences
    public bool DarkMode { get; set; }

    // Account
    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    // Computed Property
    public string FullName =>
        $"{FirstName} {LastName}".Trim();
}