namespace SupportDesk.Contracts.Responses;

public record AgentResponse(
    Guid Id,
    string Name,
    string Email,
    bool IsActive
);