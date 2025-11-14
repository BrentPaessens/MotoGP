using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MotoGP.API.Entities
{
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Address { get; set; }


        [ForeignKey("CountryId")]
        public int CountryId { get; set; }
        public Country Country { get; set; }

        [ForeignKey("RaceId")]
        public int RaceId { get; set; }
        public Race Race { get; set; }

        [Required]
        public int Number { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public bool Paid { get; set; }

  
        public Ticket(string name)
        {
            Name = name;

        }

    }
}
