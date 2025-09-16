using System.ComponentModel.DataAnnotations;
using ViewingPlanner.Domain.Enums;

namespace ViewingPlanner.Domain.Entities;

public class Viewing
{
    public int Id { get; set; }

    public int PropertyId { get; set; }

    public DateTime StartUtc { get; set; }

    [Range(1, 100)]
    public int Capacity { get; set; }

    public ViewingStatus Status { get; set; } = ViewingStatus.Planned;

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    [StringLength(50)]
    public string PublicSlug { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Property Property { get; set; } = null!;
    public virtual ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();

    // Helper properties
    public int RemainingCapacity => Capacity - Attendees.Count;
    public bool IsFull => RemainingCapacity <= 0;
}
