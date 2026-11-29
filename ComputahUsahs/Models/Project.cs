using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

/// <summary>
/// Class for projects and their associated properties
/// </summary>
public class Project
{
    /// <summary>
    /// The project's ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The Project's title; provided by the owner
    /// </summary>
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The Project's description/overview; provided by the owner
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; } = string.Empty;

    /// <summary>
    /// The date that the project was created
    /// </summary>
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The user ID of the user that owns the project
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>
    /// The project owner
    /// </summary>
    public User Owner { get; set; } = null!;

    /// <summary>
    /// The project's tickets
    /// </summary>
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    /// <summary>
    /// The project's contributors
    /// </summary>
    public ICollection<Contributor> Contributors { get; set; } = new List<Contributor>();

    /// <summary>
    /// The project's resources
    /// </summary>
    public ICollection<Resource> Resources { get; set; } = new List<Resource>();

    /// <summary>
    /// The project's created invitations
    /// </summary>
    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
}