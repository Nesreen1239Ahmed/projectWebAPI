using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace ProjectWebAPI.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly Context context;

        public CategoryRepository(Context _context)
        {
            context = _context;
        }

        public void Add(Category category)
        {
            context.Add(category);       
                
        }

        public void Delete(int id)
        {
            Category category = GetById(id);
            context.Categories.Remove(category);

        }

        public List<Category> GetAll()
        {

            return context.Categories
               .Where(c => c.IsDeleted == false)
              .Include("Products")
              .ToList();

        }

        //public Category GetById(int id)
        //{
        //    return context.Categories
        //         .Include("Products")
        //         .FirstOrDefault(c => c.Id == id);
        //}

        //public Category GetByName(string name)
        //{
        //    return context.Categories
        //                 .Include("Products")
        //                  .FirstOrDefault(c => c.Name == name);
        //}

        public Category GetById(int id)
        {
            return context.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);
        }

        public Category GetByName(string name)
        {
            return context.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Name == name);
        }

        //public Category? GetById(int id)
        //{
        //    if (id <= 0)
        //    {
        //        throw new ArgumentException("ID must be greater than zero", nameof(id));
        //    }

        //    return context.Categories
        //        .Include(c => c.Products)
        //        .FirstOrDefault(c => c.Id == id);
        //}

        //public Category? GetByName(string name)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //    {
        //        throw new ArgumentException("Name cannot be null or empty", nameof(name));
        //    }

        //    return context.Categories
        //        .Include(c => c.Products)
        //        .FirstOrDefault(c => c.Name == name);
        //}

        public void Save()
        {
            context.SaveChanges();
        }

        public void Update(Category category)
        {
            context.Update(category);

        }
    }
}
