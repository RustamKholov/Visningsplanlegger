using System.ComponentModel.DataAnnotations;

namespace ViewingPlanner.Domain.Entities;

public class Attendee
{
    public int Id { get; set; }

    public int ViewingId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(250)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public bool CheckedIn { get; set; } = false;

    public DateTime? CheckedInAt { get; set; }

    // Navigation properties
    public virtual Viewing Viewing { get; set; } = null!;
}
