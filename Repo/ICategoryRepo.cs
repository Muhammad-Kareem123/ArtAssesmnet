using DemoOne_MuhammadKareem523027.Models;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public interface ICategoryRepo:IRepo<Category>
    {
        Task<IEnumerable<Category>> GetAll();   
    }
}
