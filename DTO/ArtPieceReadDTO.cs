using System.ComponentModel.DataAnnotations;

namespace DemoOne_MuhammadKareem523027.DTO
{
    public class ArtPieceReadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        public int? CustomerId { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Name { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public string? Phone { get; set; }
        public ICollection<CategoryReadDTO>? Categories { get; set; }
    }
}
