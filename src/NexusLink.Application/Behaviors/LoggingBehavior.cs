using MediatR;
using Microsoft.Extensions.Logging;
using NexusLink.Application.Common.Interfaces;

namespace NexusLink.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(ILogger<TRequest> logger, ISharedContext sharedContext)
: IPipelineBehavior<TRequest, TResponse>
{
    private readonly ILogger _logger = logger;
    private readonly ISharedContext _sharedContext = sharedContext;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("NexusLink Request: {requestName} {@subscriberId} {@subscriberName} {@Request}",
            requestName, _sharedContext.Get(nameof(Subscriber.Id)), _sharedContext.Get(nameof(Subscriber.Name)), request);

        var response = await next();

        _logger.LogInformation("NexusLink Response: {requestName} {@Response}", requestName, response);
        return response;
    }
}
