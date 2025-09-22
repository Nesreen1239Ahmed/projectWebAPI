using ProjectWebAPI.Models;

namespace ProjectWebAPI.IRepository
{
    public interface IFavListItemsRepository
    {
        public void AddProductToFavList(FavListItems favItem);
        public void RemoveProductFromFavList(FavListItems favItem);
        public FavListItems GetfavListItem(int userId, int productId);
        public FavList GetFavListByUserId(int userId);


        List<FavListItems> GetAllItemsInFavList(int userId);


        public void UpdateFavListItems(FavListItems favListItem);
      

        public void Save();
    }
}
