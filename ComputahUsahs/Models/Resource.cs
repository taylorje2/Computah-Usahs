using System.ComponentModel.DataAnnotations;

namespace ComputahUsahs.Models;

public class Resource
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, Url]
    public string URL { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}