using AutoMapper;
using MotoGP.API.Entities;
using MotoGP.API.Models;

namespace MotoGP.API.MappingProfiles
{
    public class TicketProfile : Profile
    {
        public TicketProfile()
        {
            CreateMap<Ticket, TicketListDto>()
                .ForMember(dto => dto.ShortOrderDate, opt => opt.MapFrom(ticket => ticket.OrderDate.ToString("dd/MM")))
                .ForMember(dto => dto.countryAddress, opt => opt.MapFrom(t => t.Country.Name))
                .ForMember(dto => dto.raceName, opt => opt.MapFrom(t => t.Race.Name));

            CreateMap<Ticket, TicketDetailsDto>()
                .ForMember(dto => dto.ShortOrderDate, opt => opt.MapFrom(ticket => ticket.OrderDate.ToString("dd/MM")))
                .ForMember(dto => dto.ShortRaceDate, opt => opt.MapFrom(ticket => ticket.Race.Date.ToString("dd/MM")))
                .ForMember(dto => dto.raceName, opt => opt.MapFrom(t => t.Race.Name));


            CreateMap<TicketForCreationDto, Ticket>();
            CreateMap<TicketForUpdateDto, Ticket>();
            CreateMap<Ticket, TicketForUpdateDto>();

        }

    }
}
