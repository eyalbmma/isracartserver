using Microsoft.AspNetCore.Mvc;
using SupportDesk.Application.Interfaces;

namespace SupportDesk.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentsController : ControllerBase
{
    private readonly IAgentService _agentService;

    public AgentsController(IAgentService agentService)
    {
        _agentService = agentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveAgents()
    {
        var agents = await _agentService.GetActiveAgentsAsync();
        return Ok(agents);
    }
}