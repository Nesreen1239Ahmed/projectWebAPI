using System.Linq.Expressions;
using ProjectWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace  ProjectWebAPI.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {

        protected readonly Context Context;

        public Repository(Context _context)
        {
            Context = _context;
        }

        //******************************************************

        public void Delete(T item)
        {
            Context.Remove(item);
        }

        public List<T> GetAll(string include = null)
        {
            if (include == null)  // from default or passed from a calling function
            {
                return Context.Set<T>().ToList();
            }
            return Context.Set<T>().Include(include).ToList();
        }

        public T Get(int Id)
        {
            return Context.Set<T>().Find(Id);
        }

        //public List<T> Get(Func<T, bool> where)
        //{
        //    return Context.Set<T>().Where(where).ToList();
        //}

        public void Insert(T item)
        {
            Context.Add(item);
        }

        public void Save()
        {
            Context.SaveChanges();
        }

        public void Update(T item)
        {
            Context.Update(item);
        }
        public IQueryable<T> Get(Expression<Func<T, bool>> where, string include = null)
        {
            // إذا كان لديك Include، يمكنك استخدامه هنا
            IQueryable<T> query = Context.Set<T>();

            if (!string.IsNullOrEmpty(include))
            {
                query = query.Include(include); // إضافة علاقة الـ Include إذا كان هناك
            }

            // استخدام Where مع Expression بدلاً من Func
            return query.Where(where); // حيث أن where هو تعبير يمكن استخدامه مع IQueryable
        }

    }
}
