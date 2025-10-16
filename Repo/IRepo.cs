using Microsoft.EntityFrameworkCore.Query.Internal;

namespace DemoOne_MuhammadKareem523027.Repo
{
    public interface IRepo<T>where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetAsyncById(int id);
        Task Add(T item);
        void Update(T item);
        void Delete(T item);
        Task Save();
    }
}
