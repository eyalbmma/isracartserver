namespace SupportDesk.Domain.Events;

public record TicketAssigned(Guid TicketId, Guid AgentId, DateTime AssignedAt);