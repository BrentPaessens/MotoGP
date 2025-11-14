using System.ComponentModel.DataAnnotations;
using AutoMapper;
using MotoGP.API.Entities;
using MotoGP.API.Models;

namespace MotoGP.API.MappingProfiles
{
    public class SponsorProfile : Profile
    {
        public SponsorProfile() 
        { 
            CreateMap<Sponsor, SponsorProfile>();
            CreateMap<Sponsor, SponsorListDto>();
        }
    }
}
