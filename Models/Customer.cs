using System.ComponentModel.DataAnnotations;

namespace DemoOne_MuhammadKareem523027.Models
{
    public class Customer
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
        public ICollection<ArtPiece> ArtPieces { get; set; }
        public LoyaltyCard LoyaltyCard { get; set; }
    }
}
