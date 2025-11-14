using System.ComponentModel.DataAnnotations;

namespace MotoGP.API.Models
{
    public class RaceDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Place { get; set; }
        public string Description { get; set; }
        public int X { get; set; }
        public int Y { get; set; }


        public int Month { get; set; }
        public string ShortDate {  get; set; }
        public double TrackLenght { get; set; }

        public TimeSpan Duration { get; set; }
    }
}
