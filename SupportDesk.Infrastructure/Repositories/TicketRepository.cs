using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Interfaces;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.ValueObjects;
using SupportDesk.Infrastructure.Data;

namespace SupportDesk.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        return await _context.Tickets
            .Include(t => t.Agent)
            .Include(t => t.Notes)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(IEnumerable<Ticket> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, Status? status = null, Priority? priority = null)
    {
        var query = _context.Tickets
            .Include(t => t.Agent)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        var totalCount = await query.CountAsync();
        
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        var entry = await _context.Tickets.AddAsync(ticket);
        return entry.Entity;
    }

    public Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        return Task.CompletedTask;
    }
}