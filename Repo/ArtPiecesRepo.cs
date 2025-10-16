using DemoOne_MuhammadKareem523027.Data;
using DemoOne_MuhammadKareem523027.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public class ArtPiecesRepo : GenericRepo<ArtPiece>, IArtPiecesRepo
    {
        readonly AppDb db;
        public ArtPiecesRepo(AppDb appDb) : base(appDb)
        {
            db = appDb; 
        }

        public async Task<IEnumerable<ArtPiece>> GetAll()
        {
            return await db.ArtPieces.Include(o => o.Customer).Include(i => i.Categories).ToListAsync();
        }
    }
}
