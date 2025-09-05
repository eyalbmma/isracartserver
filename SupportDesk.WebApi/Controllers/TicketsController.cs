using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SupportDesk.Application.Interfaces;
using SupportDesk.Contracts.Requests;
using SupportDesk.WebApi.Hubs;

namespace SupportDesk.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IHubContext<TicketHub> _hubContext;
    private readonly IValidator<CreateTicketRequest> _createValidator;
    private readonly IValidator<UpdateStatusRequest> _updateStatusValidator;

    public TicketsController(
        ITicketService ticketService,
        IHubContext<TicketHub> hubContext,
        IValidator<CreateTicketRequest> createValidator,
        IValidator<UpdateStatusRequest> updateStatusValidator)
    {
        _ticketService = ticketService;
        _hubContext = hubContext;
        _createValidator = createValidator;
        _updateStatusValidator = updateStatusValidator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var ticket = await _ticketService.CreateTicketAsync(request);
        
        // Notify via SignalR
        await _hubContext.Clients.All.SendAsync("TicketCreated", ticket);
        
        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
    }

    [HttpGet]
    public async Task<IActionResult> GetTickets(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? status = null,
        [FromQuery] int? priority = null)
    {
        var result = await _ticketService.GetTicketsAsync(page, pageSize, status, priority);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicket(Guid id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket == null)
            return NotFound();
            
        return Ok(ticket);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        var validationResult = await _updateStatusValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var ticket = await _ticketService.UpdateStatusAsync(id, request);
            
            // Notify via SignalR
            await _hubContext.Clients.All.SendAsync("TicketUpdated", ticket);
            
            return Ok(ticket);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPatch("{id}/assign")]
    public async Task<IActionResult> AssignAgent(Guid id, [FromBody] AssignAgentRequest request)
    {
        try
        {
            var ticket = await _ticketService.AssignAsync(id, request);
            
            // Notify via SignalR
            await _hubContext.Clients.All.SendAsync("TicketAssigned", ticket);
            
            return Ok(ticket);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }
}