using SupportDesk.Contracts.Responses;

namespace SupportDesk.Application.Interfaces;

public interface IAgentService
{
    Task<IEnumerable<AgentResponse>> GetActiveAgentsAsync();
}