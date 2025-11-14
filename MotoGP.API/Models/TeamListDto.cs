namespace MotoGP.API.Models
{
    public class TeamListDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public List<RiderDetailsDto> Riders { get; set; }
    }
}
