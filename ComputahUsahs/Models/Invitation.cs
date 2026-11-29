using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

/// <summary>
/// Class for project invitations and their associated properties
/// </summary>
public class Invitation
{
    /// <summary>
    /// The invitation ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The code used to join the project.
    /// </summary>
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the project the invitation is for.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// The project the invitation is for.
    /// </summary>
    public Project Project { get; set; } = null!;

    /// <summary>
    /// The date the invitation was created.
    /// </summary>
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The date the invitation expires.
    /// </summary>
    public DateTime? ExpirationDate { get; set; } = DateTime.UtcNow.AddDays(7);

    /// <summary>
    /// Whether the invitation code is active.
    /// </summary>
    public bool IsActive { get; set; } = true;
}