namespace MotoGP.API.Models
{
    public class TeamSponsorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public List<SponsorListDto> Sponsor { get; set; }
    }
}
