using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MotoGP.API.Entities
{
    public class Race
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Place {  get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int Length { get; set; }
        [Required]
        public DateTime Date {  get; set; }
        [Required]
        public int X {  get; set; }
        [Required]
        public int Y { get; set; }

        [Required]
        public int LapCount { get; set; }
        [Required]
        public double AvgSpeed { get; set; }
        [Required]
        public double LapTime { get; set; }

        // navigation
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public Race(string name) 
        { 
            Name = name;
            
        }


    }
}
