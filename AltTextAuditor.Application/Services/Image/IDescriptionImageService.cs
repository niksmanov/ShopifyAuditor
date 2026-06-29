using AltTextAuditor.Domain.Description;

namespace AltTextAuditor.Application.Services.Image;

public interface IDescriptionImageService
{
    IReadOnlyList<DescriptionImage> Parse(string html);
}
