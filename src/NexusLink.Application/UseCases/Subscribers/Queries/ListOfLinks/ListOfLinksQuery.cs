using MediatR;
using NexusLink.Application.Dtos;

namespace NexusLink.Application.UseCases.Subscribers.Queries;

public record ListOfLinksQuery : IRequest<Result<IReadOnlyList<LinksDto>>>
{
    public int Count { get; set; }
}
