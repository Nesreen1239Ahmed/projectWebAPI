using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;
using ProjectWebAPI.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {

        public ICommentRepository commentRepository { get; }

        public CommentController(ICommentRepository _commentRepository) 
        {
                commentRepository = _commentRepository;
        }

        [HttpGet]
        public IActionResult Index() 
        
        {
            List<Comment> Comment = commentRepository.GetAll();
            return Ok(Comment);
        
        }

        [HttpPost]
        public IActionResult add(Comment comment)
        {
            commentRepository.Add(comment);
            commentRepository.Save();
            return Ok(comment);
     
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            Comment comment = commentRepository.GetById(id);
            return Ok(comment);
        }

        [HttpGet("commentByProdId/{prodId:int}")]
        public IActionResult GetByUserId(int prodId)
        {
            List<Comment> reviews = commentRepository.GetByProdId(prodId);
            return Ok(reviews);
        }


        [HttpDelete("{id:int}")]
        public IActionResult DeleteById(int id)
        {
            commentRepository.Delete(id);
            commentRepository.Save();

            return NoContent();
        }



        //// GET: api/<CommentController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<CommentController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<CommentController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<CommentController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<CommentController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}


    }
}
