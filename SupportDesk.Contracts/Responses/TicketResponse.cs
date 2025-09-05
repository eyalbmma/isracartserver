namespace SupportDesk.Contracts.Responses;

public record TicketResponse(
    Guid Id,
    string Title,
    string Description,
    int Priority,
    int Status,
    AgentResponse? Agent,
    DateTime CreatedAt,
    DateTime UpdatedAt
);