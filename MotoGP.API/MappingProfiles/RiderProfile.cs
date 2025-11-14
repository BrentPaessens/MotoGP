using AutoMapper;
using MotoGP.API.Entities;
using MotoGP.API.Models;

namespace MotoGP.API.MappingProfiles
{
    public class RiderProfile: Profile
    {
        public RiderProfile()
        {
            CreateMap<Rider, RiderListDto>()
                .ForMember(dto => dto.FlagNumber, opt => opt.MapFrom(r => r.CountryId))
                .ForMember(dto => dto.TeamName, opt => opt.MapFrom(r => r.Team.Name))
                .ForMember(dto => dto.RiderNumber, opt => opt.MapFrom(r => r.Number));

            CreateMap<Rider, RiderDetailsDto>();

            //CreateMap<Rider, RiderNameOnlyDto>();

        }
    }
}
