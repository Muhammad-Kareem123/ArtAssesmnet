using DemoOne_MuhammadKareem523027.Models;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public interface ILayoutCardDTO:IRepo<LoyaltyCard>
    {
        Task<IEnumerable<LoyaltyCard>> GetAll();
    }
}
