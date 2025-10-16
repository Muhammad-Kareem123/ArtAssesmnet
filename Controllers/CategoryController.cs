using DemoOne_MuhammadKareem523027.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoOne_MuhammadKareem523027.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        readonly ICategoryRepo repo;
        public CategoryController(ICategoryRepo categoryRepo)
        {
            repo = categoryRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await repo.GetAll();
            var category = categories.Select(i => new
            {
                Id = i.Id,
                Name = i.Name,
                CountOfArtPieces = i.ArtPieces.Count,
            }).OrderBy(o=>o.CountOfArtPieces).ToList();
            return Ok(category);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cate = await repo.GetAll();
            var c = cate.FirstOrDefault(o=>o.Id == id);
            if (c == null)
            {
                return NotFound();
            }
            if (c.ArtPieces != null && c.ArtPieces.Any()) { 
                return BadRequest();
            }
            repo.Delete(c);
            await repo.Save();
            return Ok();
    }
}
    }
