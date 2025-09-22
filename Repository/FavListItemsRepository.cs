using Microsoft.EntityFrameworkCore;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;

namespace ProjectWebAPI.Repository
{
    public class FavListItemsRepository : IFavListItemsRepository
    {
        private readonly Context context;

        public FavListItemsRepository(Context _context)
        {
            context = _context;
        }


        public void AddProductToFavList(FavListItems favItem)
        {
            context.FavListItems.Add(favItem);
            Save();
        }

        public List<FavListItems> GetAllItemsInFavList(int userId)
        {
            var favList = context.FavLists
                  .Include(f => f.FavListItems)
                  .ThenInclude(i => i.Product)
                  .FirstOrDefault(f => f.userId == userId);

            return favList?.FavListItems ?? new List<FavListItems>();
        }

        public FavList GetFavListByUserId(int userId)
        {
            return context.FavLists
                  .Include(f => f.FavListItems)
                  .FirstOrDefault(f => f.userId == userId);
        }

        public FavListItems GetfavListItem(int userId, int productId)
        {
            var favList = context.FavLists
               .Include(f => f.FavListItems)
               .FirstOrDefault(f => f.userId == userId);

            return favList.FavListItems.FirstOrDefault(i => i.ProductId == productId);
        }

        public void RemoveProductFromFavList(FavListItems favItem)
        {
            context.FavListItems.Remove(favItem);
            Save();
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void UpdateFavListItems(FavListItems favListItem)
        {
            throw new NotImplementedException();
        }
    }
}
