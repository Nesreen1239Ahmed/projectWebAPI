using System.Linq.Expressions;

namespace ProjectWebAPI.Repository
{
    public interface IRepository<T>
    {
        IQueryable<T> Get(Expression<Func<T, bool>> where, string include = null);
        List<T> GetAll(string? include = null);

        T Get(int id);

        //List<T> Get(Func<T, bool> where, string include);

        void Insert(T item);

        void Update(T item);

        void Delete(T item);

        void Save();
    }
}
