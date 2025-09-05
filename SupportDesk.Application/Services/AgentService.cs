using AutoMapper;
using SupportDesk.Application.Interfaces;
using SupportDesk.Contracts.Responses;

namespace SupportDesk.Application.Services;

public class AgentService : IAgentService
{
    private readonly IAgentRepository _agentRepository;
    private readonly IMapper _mapper;

    public AgentService(IAgentRepository agentRepository, IMapper mapper)
    {
        _agentRepository = agentRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AgentResponse>> GetActiveAgentsAsync()
    {
        var agents = await _agentRepository.GetActiveAgentsAsync();
        return _mapper.Map<IEnumerable<AgentResponse>>(agents);
    }
}