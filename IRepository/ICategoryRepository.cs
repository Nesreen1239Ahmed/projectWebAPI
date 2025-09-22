using ProjectWebAPI.Models;

namespace ProjectWebAPI.IRepository
{
    public interface ICategoryRepository
    {

        public void Add(Category obj);
        public void Update(Category obj);
        public void Delete(int id);
        public List<Category> GetAll();
        public Category GetById(int id);
        public Category GetByName(string name);
        public void Save();
    }
}
