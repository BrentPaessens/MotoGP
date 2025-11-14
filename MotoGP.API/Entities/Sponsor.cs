using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MotoGP.API.Entities
{
    public class Sponsor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
       
        public string? Logo { get; set; }

        public string? OfficialWebsite { get; set; }

        // navigation
        // many-to-many
        public ICollection<Team> Teams { get; set; } = new List<Team>();

        public ICollection<TeamSponsor> TeamSponsors {  get; set; } = new List<TeamSponsor>(); 

        public Sponsor(string name) 
        {
            Name = name;
        }
    }
}
