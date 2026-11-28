using System.ComponentModel.DataAnnotations;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Models;

public class Resource
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [EnumDataType(typeof(ResourceType))]
    public ResourceType Type { get; set; } = ResourceType.Link;
    [Url]
    public string? URL { get; set; } = string.Empty;
    public string? FileName { get; set; }
    public byte[]? FileData { get; set; }
    public long? FileSize { get; set; }
    public string? Description { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public Project? Project { get; set; } = null!;
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}