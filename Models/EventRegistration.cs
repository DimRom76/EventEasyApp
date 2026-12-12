using System.ComponentModel.DataAnnotations;

public class EventRegistration
{
    [Required]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]    
    public string Company { get; set; } = string.Empty;

    public bool HasAttended { get; set; }
}