using DemoOne_MuhammadKareem523027.Data;
using DemoOne_MuhammadKareem523027.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public class LoyaltRepo : GenericRepo<LoyaltyCard>, ILayoutCardDTO
    {
        readonly AppDb db;
        public LoyaltRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<LoyaltyCard>> GetAll()
        {
           return await db.LoyaltyCards.Include(o=>o.Customer).ToListAsync();
        }
    }
}
