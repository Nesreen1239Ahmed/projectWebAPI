using Microsoft.AspNetCore.Mvc;
using ProjectWebAPI.DTO;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavListController : ControllerBase
    {
        private readonly IFavListRepository favListRepository;
        private readonly Context context;

        public FavListController(IFavListRepository _favListRepository, Context _context)
        {
            favListRepository = _favListRepository;
            context = _context;

        }

        [HttpPost("CreateFavList")]
        public IActionResult CreateFavList(FavListDto favListDto, FavList favList)
        {


            favList.userId = favListDto.UserId;
            favListRepository.CreateFavList(favList);
            favListRepository.Save();
            return Ok();
        }


        [HttpGet("GetFavListByUserId")]
        public IActionResult GetFavListByUserId(int userID)
        {
            var favList = favListRepository.GetFavListByUserID(userID);
            if (favList == null)
            {
                return NotFound("Favorites list not found.");
            }
            return Ok(favList);
        }


    }
}
