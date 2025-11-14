using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MotoGP.API.Entities
{
    public class Team
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string? Logo { get; set; }

        // navigation
        // many-to-many
        public ICollection<Sponsor> Sponsors { get; set; } = new List<Sponsor>();

        public ICollection<TeamSponsor> TeamSponsors { get; set; } = new List<TeamSponsor>();

        // navigation
        public ICollection<Rider> Riders { get; set; } = new List<Rider>(); 

        public Team(string name) 
        {
            Name = name;
        }
    }
}
