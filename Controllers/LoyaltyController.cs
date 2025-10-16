using DemoOne_MuhammadKareem523027.DTO;
using DemoOne_MuhammadKareem523027.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoOne_MuhammadKareem523027.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoyaltyController : ControllerBase
    {
        readonly ILayoutCardDTO repo;
        public LoyaltyController(ILayoutCardDTO layoutCard)
        {
            repo = layoutCard;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var loys = await repo.GetAll();
            var loy = loys.Where(i => i.Balance > 0).Select(e => new LoyltyCardReadDTO
            {
                Id = e.Id,
                Balance = e.Balance,
                CardNumber = e.CardNumber,
                CustomerId = e.CustomerId,
                customerName = e.Customer.Name,
            }).OrderBy(o => o.customerName).ToList();
            return Ok(loy);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> put(int id,LoyltyCardReadDTO loyltyCard)
        {
            var cards = await repo.GetAll();
            var card = cards.FirstOrDefault(i=>i.Id == id);
            if (card == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            card.CardNumber = loyltyCard.CardNumber;
            
            card.Balance = loyltyCard.Balance;
            repo.Update(card);
            await repo.Save();
            return Ok(card);
            

        }
    }
}
