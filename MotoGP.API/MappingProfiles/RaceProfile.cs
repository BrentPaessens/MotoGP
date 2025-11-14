using AutoMapper;
using MotoGP.API.Entities;
using MotoGP.API.Models;

namespace MotoGP.API.MappingProfiles
{
    public class RaceProfile: Profile
    {
        public RaceProfile() 
        {
            CreateMap<Race, RaceDetailsDto>()
                .ForMember(dto => dto.Month, opt => opt.MapFrom(race => race.Date.Month))
                .ForMember(dto => dto.ShortDate, opt => opt.MapFrom(race => race.Date.ToString("dd/MM")))
                .ForMember(dto => dto.TrackLenght, opt => opt.MapFrom(race => race.Length / 1000.0));

            CreateMap<Race, RaceListDto>()
                .ForMember(dto => dto.Month, opt => opt.MapFrom(race => race.Date.Month))
                .ForMember(dto => dto.ShortDate, opt => opt.MapFrom(race => race.Date.ToString("dd/MM")));

        }
    }
}
