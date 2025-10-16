using DemoOne_MuhammadKareem523027.Data;
using DemoOne_MuhammadKareem523027.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public class CustomerRepo : GenericRepo<Customer>, ICustomerRepo
    {
        readonly AppDb _db;
        public CustomerRepo(AppDb appDb) : base(appDb)
        {
            _db = appDb;
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await _db.Customers.Include(o=>o.ArtPieces).Include(o=>o.LoyaltyCard).ToListAsync();
        }
    }
}
