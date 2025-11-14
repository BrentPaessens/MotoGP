using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MotoGP.API.Entities
{
    public class Country
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        // navigation
        public ICollection<Rider> Riders { get; set; } = new List<Rider>();

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public Country(string name) 
        { 
            Name = name;
        }

    }
}
