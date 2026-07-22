using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Event name must be between 3 and 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(400, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 400 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7);

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Capacity must be between 1 and 10,000.")]
    public int Capacity { get; set; } = 50;

    [Range(0, 10000)]
    public int AttendeesCheckedIn { get; set; }

    public List<Registration> Registrations { get; set; } = [];
}
