using NexusLink.Application.Common.Security;

namespace NexusLink.Application.UseCases.Links.Queries;

public record VisitShortenLinkQuery : IAnonymousRequest, IRequest<Result<string>>
{
    public string ShortCode { get; set; }
    public string Password { get; set; }
    public string ClientMetaData { get; set; }
}
