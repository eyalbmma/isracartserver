using SupportDesk.Contracts.Common;
using SupportDesk.Contracts.Requests;
using SupportDesk.Contracts.Responses;

namespace SupportDesk.Application.Interfaces;

public interface ITicketService
{
    Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request);
    Task<PagedResult<TicketResponse>> GetTicketsAsync(int page = 1, int pageSize = 10, 
        int? status = null, int? priority = null);
    Task<TicketResponse?> GetByIdAsync(Guid id);
    Task<TicketResponse> UpdateStatusAsync(Guid id, UpdateStatusRequest request);
    Task<TicketResponse> AssignAsync(Guid id, AssignAgentRequest request);
}