using AutoMapper;
using SupportDesk.Application.Interfaces;
using SupportDesk.Contracts.Common;
using SupportDesk.Contracts.Requests;
using SupportDesk.Contracts.Responses;
using SupportDesk.Domain.Entities;
using SupportDesk.Domain.Events;
using SupportDesk.Domain.ValueObjects;

namespace SupportDesk.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IAgentRepository _agentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TicketService(
        ITicketRepository ticketRepository,
        IAgentRepository agentRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _ticketRepository = ticketRepository;
        _agentRepository = agentRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request)
    {
        var ticket = new Ticket(request.Title, request.Description, (Priority)request.Priority);
        await _ticketRepository.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        // Raise domain event
        var ticketCreated = new TicketCreated(ticket.Id, ticket.Title, ticket.CreatedAt);
        
        return _mapper.Map<TicketResponse>(ticket);
    }

    public async Task<PagedResult<TicketResponse>> GetTicketsAsync(int page = 1, int pageSize = 10, 
        int? status = null, int? priority = null)
    {
        Status? statusFilter = status.HasValue ? (Status)status.Value : null;
        Priority? priorityFilter = priority.HasValue ? (Priority)priority.Value : null;
        
        var result = await _ticketRepository.GetPagedAsync(page, pageSize, statusFilter, priorityFilter);
        var ticketResponses = _mapper.Map<IEnumerable<TicketResponse>>(result.Items);
        
        return new PagedResult<TicketResponse>(ticketResponses, result.TotalCount, page, pageSize);
    }

    public async Task<TicketResponse?> GetByIdAsync(Guid id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        return ticket == null ? null : _mapper.Map<TicketResponse>(ticket);
    }

    public async Task<TicketResponse> UpdateStatusAsync(Guid id, UpdateStatusRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null)
            throw new ArgumentException("Ticket not found", nameof(id));

        var oldStatus = ticket.Status;
        ticket.UpdateStatus((Status)request.Status);
        await _ticketRepository.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        // Raise domain event
        var statusChanged = new TicketStatusChanged(ticket.Id, oldStatus, ticket.Status, ticket.UpdatedAt);
        
        return _mapper.Map<TicketResponse>(ticket);
    }

    public async Task<TicketResponse> AssignAsync(Guid id, AssignAgentRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null)
            throw new ArgumentException("Ticket not found", nameof(id));

        var agent = await _agentRepository.GetByIdAsync(request.AgentId);
        if (agent == null)
            throw new ArgumentException("Agent not found", nameof(request.AgentId));

        ticket.AssignToAgent(request.AgentId);
        await _ticketRepository.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        
        // Raise domain event
        var ticketAssigned = new TicketAssigned(ticket.Id, request.AgentId, ticket.UpdatedAt);
        
        return _mapper.Map<TicketResponse>(ticket);
    }
}