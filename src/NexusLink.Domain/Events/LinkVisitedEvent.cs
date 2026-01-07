using MediatR;
using NexusLink.Domain.Entities;

namespace NexusLink.Domain.Events;

public class LinkVisitedEvent(LinkVisit linkVisit) : INotification
{
    public LinkVisit LinkVisit { get; } = linkVisit;
}
