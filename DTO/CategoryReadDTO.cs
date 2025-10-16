using DemoOne_MuhammadKareem523027.Models;
using System.ComponentModel.DataAnnotations;

namespace DemoOne_MuhammadKareem523027.DTO
{
    public class CategoryReadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public ICollection<ArtPieceReadDTO>? ArtPieces { get; set; }
    }
}
