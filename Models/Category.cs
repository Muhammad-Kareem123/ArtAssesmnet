using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Models
{
    [Index(nameof(Name),IsUnique =true)]
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public ICollection<ArtPiece> ArtPieces { get; set; }
    }
}
