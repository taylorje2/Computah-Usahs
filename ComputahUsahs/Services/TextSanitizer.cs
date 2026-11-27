using Ganss.Xss;

namespace ComputahUsahs.Services;

public class RichTextSanitizer
{
    private readonly HtmlSanitizer _sanitizer = new();

    public RichTextSanitizer()
    {
        _sanitizer.AllowedAttributes.Add("class");
        _sanitizer.AllowedAttributes.Add("data-list");
        _sanitizer.AllowedAttributes.Add("data-language");
    }

    public string Sanitize(string? content)
    {
        return _sanitizer.Sanitize(content ?? string.Empty);
    }
}