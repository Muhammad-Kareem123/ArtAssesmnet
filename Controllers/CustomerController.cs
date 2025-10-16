using DemoOne_MuhammadKareem523027.DTO;
using DemoOne_MuhammadKareem523027.Models;
using DemoOne_MuhammadKareem523027.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoOne_MuhammadKareem523027.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        readonly ICustomerRepo repo;
        public CustomerController(ICustomerRepo customerRepo)
        {
            repo = customerRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await repo.GetAll();
            
            var customer = customers.Select(e => new 
            {
                Id = e.Id,
                Email = e.Email,
                Name = e.Name,
                Phone = e.Phone,
                
                loylty = new LoyltyCardReadDTO
                {
                    Id = e.LoyaltyCard.Id,
                    CardNumber = e.LoyaltyCard.CardNumber,
                    Balance = e.LoyaltyCard.Balance,
                    CustomerId = e.Id,
                    
                },
                ArtPieces = e.ArtPieces.Select(e => new ArtPieceReadDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    CustomerId = e.Id,
                    Price = e.Price,
                   
                }).ToList(),
                total = e.ArtPieces.Sum(o=>o.Price)
            }).OrderByDescending(o => o.total).ToList();
            return Ok(customer);
        }
    }
}
