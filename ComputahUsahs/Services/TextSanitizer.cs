using Ganss.Xss;

namespace ComputahUsahs.Services;

/// <summary>
/// Sanitizes HTML produced by rich-text editors before it is stored or rendered.
/// </summary>
public class RichTextSanitizer
{
    // Configured sanitizer instance that removes unsafe HTML tags and attributes.
    private readonly HtmlSanitizer _sanitizer = new();

    /// <summary>
    /// Initializes the sanitizer and permits attributes needed for lists and code blocks.
    /// </summary>
    public RichTextSanitizer()
    {
        // Preserve CSS classes and editor metadata required for rich content layout.
        _sanitizer.AllowedAttributes.Add("class");
        _sanitizer.AllowedAttributes.Add("data-list");
        _sanitizer.AllowedAttributes.Add("data-language");
    }

    /// <summary>
    /// Removes unsafe HTML from rich text content.
    /// </summary>
    /// <param name="content">The content to sanitize.</param>
    /// <returns>The sanitized HTML string.</returns>
    public string Sanitize(string? content)
    {
        return _sanitizer.Sanitize(content ?? string.Empty);
    }
}