using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Registration
{
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 60 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "You can register between 1 and 10 seats.")]
        public int NumberOfSeats { get; set; } = 1;

        [Range(1, int.MaxValue, ErrorMessage = "Please select an event.")]
        public int EventId { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public EventItem? Event { get; set; }
}
