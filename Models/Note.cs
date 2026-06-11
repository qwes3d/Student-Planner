using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Models;

public class Note
{
    public int Id { get; set; }

    [Required]


    public string Title { get; set; } = "";

    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string UserId { get; set; } = "";

}