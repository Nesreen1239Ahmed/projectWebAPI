using ProjectWebAPI.Models;
using ProjectWebAPI.Repository;

namespace ProjectWebAPI.IRepository
{
    public interface ICommentRepository 
    {
        public void Add(Comment comment);
        public void Delete(int id);
        public List<Comment> GetAll();
        public Comment GetById(int id);
        public List<Comment> GetByProdId(int prodId);
        public void Save();
    }
}
