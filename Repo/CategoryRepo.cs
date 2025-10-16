using DemoOne_MuhammadKareem523027.Data;
using DemoOne_MuhammadKareem523027.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public class CategoryRepo : GenericRepo<Category>, ICategoryRepo

    {
        //readonly AppDb db;
        public CategoryRepo(AppDb appDb) : base(appDb)
        {
           // db = appDb;
        }

        public async Task<IEnumerable<Category>> GetAll()
        {
           return await db.Categories.Include(o=>o.ArtPieces).ThenInclude(o=>o.Customer).ThenInclude(i=>i.LoyaltyCard).ToListAsync();
        }
    }
}
