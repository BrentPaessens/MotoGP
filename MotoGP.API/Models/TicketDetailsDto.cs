namespace MotoGP.API.Models
{
    public class TicketDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string raceName { get; set; }

        public string ShortRaceDate { get; set; }

        public int Number { get; set; }

        public string ShortOrderDate { get; set; }
    }
}

