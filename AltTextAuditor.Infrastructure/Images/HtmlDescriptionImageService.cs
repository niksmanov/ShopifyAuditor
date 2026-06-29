using AltTextAuditor.Application.Services.Image;
using AltTextAuditor.Domain.Description;
using HtmlAgilityPack;

namespace AltTextAuditor.Infrastructure.Images;

public class HtmlDescriptionImageService : IDescriptionImageService
{
    public IReadOnlyList<DescriptionImage> Parse(string html)
    {
        var htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(html);

        var images = htmlDocument.DocumentNode.SelectNodes("//img") ?? Enumerable.Empty<HtmlNode>();

        return images
            .Select(image => new DescriptionImage(
                image.GetAttributeValue("src", string.Empty),
                image.GetAttributeValue("alt", string.Empty)))
            .ToArray();
    }
}
