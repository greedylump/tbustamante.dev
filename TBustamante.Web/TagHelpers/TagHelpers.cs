using Microsoft.AspNetCore.Razor.TagHelpers;

namespace TBustamante.Web.TagHelpers;

[HtmlTargetElement("a", Attributes = "href")]
public sealed class ExternalLinkTagHelper : TagHelper
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ExternalLinkTagHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override int Order => 1000;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var href = output.Attributes["href"]?.Value?.ToString();

        if (string.IsNullOrWhiteSpace(href))
            return;

        if (!Uri.TryCreate(href, UriKind.Absolute, out var uri))
            return;

        if (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps)
            return;

        var currentHost = _httpContextAccessor.HttpContext?.Request.Host.Host;

        if (string.Equals(uri.Host, currentHost, StringComparison.OrdinalIgnoreCase))
            return;

        output.Attributes.SetAttribute("target", "_blank");
        output.Attributes.SetAttribute("rel", "noopener noreferrer");
    }
}