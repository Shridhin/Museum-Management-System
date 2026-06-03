using System.ComponentModel.DataAnnotations;

namespace Museum_Management_System.Models
{
    public class Gallery
    {
        [Key]
        public int GalleryId { get; set; }

        public string Name { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        public string?ImagePath { get; set; }  // NEW
    }
}
