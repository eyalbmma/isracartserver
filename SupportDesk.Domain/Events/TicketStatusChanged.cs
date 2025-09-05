using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Domain.Events;

public record TicketStatusChanged(Guid TicketId, Status OldStatus, Status NewStatus, DateTime ChangedAt);