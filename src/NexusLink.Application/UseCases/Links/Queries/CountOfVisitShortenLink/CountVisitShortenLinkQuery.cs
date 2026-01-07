using NexusLink.Application.Dtos;

namespace NexusLink.Application.UseCases.Links.Queries;

public record CountVisitShortenLinkQuery : IRequest<Result<CountOfVisitLinkDto>>
{
    public int LinkId { get; set; }
}
