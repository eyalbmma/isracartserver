using Microsoft.AspNetCore.Mvc;

namespace SupportDesk.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Simplified/mocked authentication
        if (string.IsNullOrEmpty(request.Email))
            return BadRequest("Email is required");

        var response = new LoginResponse
        {
            Token = "mock-jwt-token",
            Agent = new AgentInfo
            {
                Id = Guid.NewGuid(),
                Name = "Mock Agent",
                Email = request.Email
            }
        };

        return Ok(response);
    }
}

public record LoginRequest(string Email, string Password);

public record LoginResponse
{
    public string Token { get; init; }
    public AgentInfo Agent { get; init; }
}

public record AgentInfo
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Email { get; init; }
}