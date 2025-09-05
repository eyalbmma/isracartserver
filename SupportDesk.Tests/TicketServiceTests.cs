using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Mapping;
using SupportDesk.Application.Services;
using SupportDesk.Contracts.Requests;
using SupportDesk.Domain.ValueObjects;
using SupportDesk.Infrastructure.Data;
using SupportDesk.Infrastructure.Repositories;

namespace SupportDesk.Tests;

public class TicketServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly TicketService _ticketService;

    public TicketServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        var ticketRepository = new TicketRepository(_context);
        var agentRepository = new AgentRepository(_context);
        var unitOfWork = new EfUnitOfWork(_context);

        _ticketService = new TicketService(ticketRepository, agentRepository, unitOfWork, _mapper);
    }

    [Fact]
    public async Task CreateTicketAsync_ShouldCreateTicket_WhenValidRequest()
    {
        // Arrange
        var request = new CreateTicketRequest("Test Ticket", "Test Description", (int)Priority.High);

        // Act
        var result = await _ticketService.CreateTicketAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Test Ticket");
        result.Description.Should().Be("Test Description");
        result.Priority.Should().Be((int)Priority.High);
        result.Status.Should().Be((int)Status.Open);
    }

    [Fact]
    public async Task GetTicketsAsync_ShouldReturnPagedResult()
    {
        // Arrange
        var request1 = new CreateTicketRequest("Ticket 1", "Description 1", (int)Priority.Low);
        var request2 = new CreateTicketRequest("Ticket 2", "Description 2", (int)Priority.High);
        
        await _ticketService.CreateTicketAsync(request1);
        await _ticketService.CreateTicketAsync(request2);

        // Act
        var result = await _ticketService.GetTicketsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}