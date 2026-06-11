using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Models;

public class Assignment
{
    public int Id { get; set; }

    [Required]

    public string Title { get; set; } = "";

    public string CourseName { get; set; } = "";

    public DateTime DueDate { get; set; } = DateTime.Now;

    public bool Completed { get; set; }

    public string Priority { get; set; } = "Medium";

    public string UserId { get; set; } = "";
}