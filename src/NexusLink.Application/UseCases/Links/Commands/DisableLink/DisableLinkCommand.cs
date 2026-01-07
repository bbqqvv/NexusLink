namespace NexusLink.Application.UseCases.Links.Commands;

public record DisableLinkCommand(int Id) : IRequest<Result<bool>>;
