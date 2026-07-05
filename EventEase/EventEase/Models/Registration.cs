using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    /// <summary>
    /// Backing model for the Registration Form.
    /// DataAnnotations here drive the built-in Blazor validation
    /// (DataAnnotationsValidator + ValidationSummary/ValidationMessage).
    /// </summary>
    public class Registration
    {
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

        [Required(ErrorMessage = "Please select an event.")]
        public int EventId { get; set; }
    }
}
