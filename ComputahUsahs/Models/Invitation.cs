using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

public class Invitation
{
    public int Id { get; set; }

    [Required]
    public string Code { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    // Default expiration is seven days
    public DateTime? ExpirationDate { get; set; } = DateTime.UtcNow.AddDays(7);
    public bool IsActive { get; set; } = true;
}