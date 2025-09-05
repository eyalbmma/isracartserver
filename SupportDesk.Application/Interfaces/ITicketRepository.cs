using SupportDesk.Domain.Entities;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<(IEnumerable<Ticket> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, Status? status = null, Priority? priority = null);
    Task<Ticket> AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
}