using Ganss.Xss;

namespace ComputahUsahs.Services;

/// <summary>
/// Sanitizes ticket text before it is saved or shown.
/// </summary>
public class RichTextSanitizer
{
    private readonly HtmlSanitizer _sanitizer = new();

    public RichTextSanitizer()
    {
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