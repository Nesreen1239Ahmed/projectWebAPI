using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;

namespace ProjectWebAPI.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly Context context;

        public CommentRepository(Context _context)
        {
            context = _context;
        }

        public void Add(Comment comment)
        {
            context.Add(comment);
        }

        public void Delete(int id)
        {
            Comment comment = GetById(id);
            context.Remove(comment);
        }

        public List<Comment> GetAll()
        {
            return context.Comments.ToList();
        }

        public Comment GetById(int id)
        {
            return context.Comments.FirstOrDefault(r => r.Id == id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public List<Comment> GetByProdId(int prodId)
        {
            return context.Comments
                .Where(r => r.ProductId == prodId)
                .ToList();
        }

    }
}
