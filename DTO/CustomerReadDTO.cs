using System.ComponentModel.DataAnnotations;

namespace DemoOne_MuhammadKareem523027.DTO
{
    public class CustomerReadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public LoyltyCardReadDTO loylty { get;set; }
        public ICollection<ArtPieceReadDTO> ArtPieces { get; set; }
    }
}
