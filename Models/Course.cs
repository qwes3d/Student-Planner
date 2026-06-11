using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Models;

public class Course
{
    public int Id { get; set; }

    [Required]

    public string Name { get; set; } = "";

    public string Instructor { get; set; } = "";

    public string Schedule { get; set; } = "";

    public string Description { get; set; } = "";

    public string Color { get; set; } = "#0d6efd";

    public string UserId { get; set; } = "";
}