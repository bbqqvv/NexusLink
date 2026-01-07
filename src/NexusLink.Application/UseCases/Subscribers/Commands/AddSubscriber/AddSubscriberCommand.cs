using NexusLink.Application.Common.Security;

namespace NexusLink.Application.UseCases.Subscribers.Commands;

public record AddSubscriberCommand(string Email, string Name) : IAnonymousRequest, IRequest<Result<Guid>>;
