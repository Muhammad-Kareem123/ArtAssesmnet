using System.ComponentModel.DataAnnotations;
using DemoOne_MuhammadKareem523027.Models;

namespace DemoOne_MuhammadKareem523027.DTO
{
    public class LoyltyCardReadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        public decimal Balance { get; set; }
        public int? CustomerId { get; set; }
        public string? customerName { get; set; }
     
    }
}
