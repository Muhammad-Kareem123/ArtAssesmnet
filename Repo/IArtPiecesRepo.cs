using DemoOne_MuhammadKareem523027.Models;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public interface IArtPiecesRepo:IRepo<ArtPiece>
    {
        Task<IEnumerable<ArtPiece>> GetAll();
    }
}
