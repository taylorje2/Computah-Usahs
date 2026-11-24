using ComputahUsahs.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; } = string.Empty;

    // Defaults to backlog when ticket is first created
    public TicketStatus Status { get; set; } = TicketStatus.Backlog;

    // Defaults to low priority when ticket is first created
    public TicketPriority Priority { get; set; } = TicketPriority.Low;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; } 

    public int ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public string? AssignedUserId { get; set; }

    public User? AssignedUser { get; set; }
}