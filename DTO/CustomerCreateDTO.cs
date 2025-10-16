using DemoOne_MuhammadKareem523027.Models;
using System.ComponentModel.DataAnnotations;

namespace DemoOne_MuhammadKareem523027.DTO
{
    public class CustomerCreateDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public ICollection<int> ArtPiecesId { get; set; }
        public LoyaltyCard LoyaltyCard { get; set; }
    }
}
