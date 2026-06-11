using System.ComponentModel.DataAnnotations;

namespace StudentPlanner.Models;

public class EventItem
{
    public int Id { get; set; }

    [Required]

    public string Title { get; set; } = "";

    public DateTime EventDate { get; set; } = DateTime.Now;

    public string Location { get; set; } = "";

    public string UserId { get; set; } = "";

    }