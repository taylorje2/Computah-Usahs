using ComputahUsahs.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ComputahUsahs.Models;

/// <summary>
/// Class for tickets and their properties.
/// </summary>
public class Ticket
{
    /// <summary>
    /// The ticket ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The ticket title.
    /// </summary>
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The ticket description/details.
    /// </summary>
    [StringLength(2000)]
    public string? Description { get; set; } = string.Empty;

    /// <summary>
    /// The ticket's status.
    /// </summary>
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus Status { get; set; } = TicketStatus.Backlog;

    /// <summary>
    /// The ticket's priority.
    /// </summary>
    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority Priority { get; set; } = TicketPriority.Low;

    /// <summary>
    /// The date the ticket was created.
    /// </summary>
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The date the ticket is due.
    /// </summary>
    public DateTime? DueDate { get; set; } 

    /// <summary>
    /// The ID of the project the ticket is for.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// The project the ticket is for; not sent in JSON.
    /// </summary>
    [JsonIgnore]
    public Project? Project { get; set; } = null!;

    /// <summary>
    /// The ID of the user the ticket is assigned to.
    /// </summary>
    public string? AssignedUserId { get; set; }
    
    /// <summary>
    /// The user the ticket is assigned to; not sent in JSON.
    /// </summary>
    [JsonIgnore]
    public User? AssignedUser { get; set; }
}