using ComputahUsahs.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

public class Contributor
{
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public ContributorRole ContributorRole { get; set; } = ContributorRole.Contributor;
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}