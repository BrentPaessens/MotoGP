using AutoMapper;
using MotoGP.API.Entities;
using MotoGP.API.Models;

namespace MotoGP.API.MappingProfiles
{
    public class TeamProfile: Profile
    {
        public TeamProfile()
        {
            CreateMap<Team, TeamListDto>();
            
            
            CreateMap<Team, TeamSponsorDto>()
                .ForMember(dto => dto.Sponsor, opt => opt.MapFrom(t => t.Sponsors));
        }
            
    }
}
