using System.ComponentModel.DataAnnotations;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Models;

/// <summary>
/// Class for project resources and their properties.
/// </summary>
public class Resource
{
    /// <summary>
    /// The resource ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The resource title.
    /// </summary>
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Whether the resource is a link or uploaded file.
    /// </summary>
    [EnumDataType(typeof(ResourceType))]
    public ResourceType Type { get; set; } = ResourceType.Link;

    /// <summary>
    /// The URL for a link resource.
    /// </summary>
    [Url]
    public string? URL { get; set; } = string.Empty;

    /// <summary>
    /// The name of the uploaded file.
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// The data from the uploaded file.
    /// </summary>
    public byte[]? FileData { get; set; }

    /// <summary>
    /// The uploaded file size.
    /// </summary>
    public long? FileSize { get; set; }

    /// <summary>
    /// A description of the resource.
    /// </summary>
    public string? Description { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the project the resource is for.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// The project the resource is for.
    /// </summary>
    public Project? Project { get; set; } = null!;

    /// <summary>
    /// The date the resource was added.
    /// </summary>
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
}