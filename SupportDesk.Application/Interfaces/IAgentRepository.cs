using SupportDesk.Domain.Entities;

namespace SupportDesk.Application.Interfaces;

public interface IAgentRepository
{
    Task<Agent?> GetByIdAsync(Guid id);
    Task<IEnumerable<Agent>> GetActiveAgentsAsync();
    Task<Agent> AddAsync(Agent agent);
}