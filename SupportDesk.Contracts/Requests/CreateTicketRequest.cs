namespace SupportDesk.Contracts.Requests;

public record CreateTicketRequest(
    string Title,
    string Description,
    int Priority
);