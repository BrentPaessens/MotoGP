namespace MotoGP.API.Models
{
    public class RaceListDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Place { get; set; }
        public int X { get; set; }
        public int Y { get; set; }


        public int Month { get; set; }
        public string ShortDate { get; set; }
    }
}
