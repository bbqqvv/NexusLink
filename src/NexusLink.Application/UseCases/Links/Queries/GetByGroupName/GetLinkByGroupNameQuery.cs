using NexusLink.Application.Dtos;

namespace NexusLink.Application.UseCases.Links.Queries;
public record GetLinkByGroupNameQuery(string GroupName) : IRequest<Result<IEnumerable<LinksDto>>>;
