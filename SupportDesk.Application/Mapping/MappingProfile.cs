using AutoMapper;
using SupportDesk.Contracts.Responses;
using SupportDesk.Domain.Entities;

namespace SupportDesk.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Ticket, TicketResponse>()
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => (int)src.Priority))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));

        CreateMap<Agent, AgentResponse>();
    }
}