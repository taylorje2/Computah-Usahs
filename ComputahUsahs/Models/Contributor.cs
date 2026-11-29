using ComputahUsahs.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

/// <summary>
/// Class for project contributors
/// </summary>
public class Contributor
{
    /// <summary>
    /// The ID of the project the contributor is in.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// The project the contributor is in.
    /// </summary>
    public Project Project { get; set; } = null!;

    /// <summary>
    /// The ID of the contributor/user.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The contributor/user.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// The role of the contributor.
    /// </summary>
    public ContributorRole ContributorRole { get; set; } = ContributorRole.Contributor;

    /// <summary>
    /// The date the contributor joined the project.
    /// </summary>
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}