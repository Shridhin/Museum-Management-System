using System.ComponentModel.DataAnnotations;

namespace Museum_Management_System.Models
{
    public class Artist
    {
        [Key]
        public int ArtistId { get; set; }

        public string? Name { get; set; }

        public string? Country { get; set; }

        public string? Biography { get; set; }
    }
}
