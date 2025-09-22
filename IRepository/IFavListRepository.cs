using ProjectWebAPI.Models;

namespace ProjectWebAPI.IRepository
{
    public interface IFavListRepository
    {

        public FavList GetFavListByUserID(int userID);
        public void CreateFavList(FavList favList);
        public FavList GetfavListById(int id);

        public void UpdateFavList(FavList favList);
        public void DeleteFavList(int id);


        public void Save();

    }
}
