using DemoOne_MuhammadKareem523027.DTO;
using DemoOne_MuhammadKareem523027.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace DemoOne_MuhammadKareem523027.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtPieceController : ControllerBase
    {
       readonly IArtPiecesRepo repo;
        readonly ICategoryRepo categoryRepo;
        readonly ICustomerRepo customerRepo;
        public ArtPieceController(IArtPiecesRepo piecesRepo,ICategoryRepo categoryRepo,ICustomerRepo customerRepo)
        {
            repo = piecesRepo;
            this.categoryRepo = categoryRepo;
            this.customerRepo = customerRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pieces = await repo.GetAll();
            var piece = pieces.Select(c => new 
            {
                Id = c.Id,
                Description = c.Description,
                Email = c.Customer.Email,
                CustomerId = c.CustomerId,
                Name = c.Customer.Name,
                Phone = c.Customer.Phone,
                Price = c.Price,
                Title = c.Title,
                
                Categories = c.Categories.Select(i => new 
                {
                    Id = i.Id,
                    Name = i.Name,
                    total = i.ArtPieces.Sum(o=>o.Price),
                }).ToList(),
            }).OrderByDescending(o=>o.Price).ToList();
            return Ok(piece);

        }
        [HttpGet("Category")]
        public async Task<IActionResult> GetByCategory()
        {
            var cates = await categoryRepo.GetAll();
            var cate = cates.Select(i => new 
            {
                Id= i.Id,
                Name = i.Name,
                ArtPieces = i.ArtPieces.Select(o => new ArtPieceReadDTO
                {

                    Id = o.Id,
                    Description= o.Description,
                    Price = o.Price,
                    Title = o.Title,
                    
        
                    
                }).ToList(),
                numofpiec =i.ArtPieces?.Count??0,
                Avg = i.ArtPieces.Average(o=>o.Price)

            }).ToList();
            return Ok(cate);
        }
        [HttpGet("distinct-Customer")]
        public async Task<IActionResult> GetDis()
        {
            var customers = await customerRepo.GetAll();
            var customer = customers.Where(o=>o.ArtPieces.Count >= 1).ToList();
            if (customer != null)
            {
                return Ok(customer);
            }
            return NotFound();
        }
        [HttpGet("Summary")]
        public async Task<IActionResult> GetSummary()
        {
            var categories = await categoryRepo.GetAll();
            var cate = categories.GroupBy(o=>o.Name).Select(e => new
            {
                Id = e.Select(o=>o.Id),
                Name = e.Key,
                
                ArtPieces = e.Select(o => new 
                {
                    Id = o.ArtPieces.Select(i=>i.Id),
                    Description = o.ArtPieces.Select(i=>i.Description),
                    CustomerId = o.ArtPieces.Select(i=>i.CustomerId),
                    Name = o.ArtPieces.Select(u=>u.Customer.Name),
                    Email = o.ArtPieces.Select(u=>u.Customer.Email),
                    Phone = o.ArtPieces.Select(i=>i.Customer.Phone),
                    Price = o.ArtPieces.Select(o=>o.Price),
                    Title = o.ArtPieces.Select(o=>o.Title),
                   Revenue = o.ArtPieces.Sum(o=>o.Price),

                }).OrderByDescending(o=>o.Revenue).ToList(),
            }).ToList();
            return Ok(cate);
        }
    }
}
