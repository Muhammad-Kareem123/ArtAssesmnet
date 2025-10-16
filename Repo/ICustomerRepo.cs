using DemoOne_MuhammadKareem523027.Models;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public interface ICustomerRepo:IRepo<Customer>
    {
        Task<IEnumerable<Customer>> GetAll();
    }
}
