using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Interfaces;
using SupportDesk.Domain.Entities;
using SupportDesk.Infrastructure.Data;

namespace SupportDesk.Infrastructure.Repositories;

public class AgentRepository : IAgentRepository
{
    private readonly AppDbContext _context;

    public AgentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Agent?> GetByIdAsync(Guid id)
    {
        return await _context.Agents.FindAsync(id);
    }

    public async Task<IEnumerable<Agent>> GetActiveAgentsAsync()
    {
        return await _context.Agents
            .Where(a => a.IsActive)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<Agent> AddAsync(Agent agent)
    {
        var entry = await _context.Agents.AddAsync(agent);
        return entry.Entity;
    }
}