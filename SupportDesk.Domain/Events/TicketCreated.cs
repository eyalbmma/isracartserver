namespace SupportDesk.Domain.Events;

public record TicketCreated(Guid TicketId, string Title, DateTime CreatedAt);