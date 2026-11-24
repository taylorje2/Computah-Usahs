using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; } = string.Empty;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public string OwnerId { get; set; } = string.Empty;

    public User Owner { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public ICollection<Contributor> Contributors { get; set; } = new List<Contributor>();

    public ICollection<Resource> Resources { get; set; } = new List<Resource>();

    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
}