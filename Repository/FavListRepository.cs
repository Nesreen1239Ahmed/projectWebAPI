using Microsoft.EntityFrameworkCore;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;

namespace ProjectWebAPI.Repository
{
    public class FavListRepository : IFavListRepository
    {
        private readonly Context context;

        public FavListRepository(Context _context)
        {
            context = _context;

        
        }

        public void CreateFavList(FavList favList)
        {
          context.FavLists.Add(favList);
        }

        public void DeleteFavList(int id)
        {
            var favList = GetfavListById(id);
            if (favList != null) 
            { 
                context.FavLists.Remove(favList);
            }

        }

        public FavList GetfavListById(int id)
        {
            return context.FavLists
                .Include(f => f.FavListItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(f => f.Id == id);

        }

        public FavList GetFavListByUserID(int userID)
        {
            return context.FavLists
               .Include(f => f.FavListItems)
               .ThenInclude(i => i.Product)
               .FirstOrDefault(f => f.userId == userID);

        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void UpdateFavList(FavList favList)
        {
         context.Update(favList);
        }
    }
}
