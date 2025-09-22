using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectWebAPI.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string ?Name { get; set; }

        [DisplayFormat(NullDisplayText = "No Description yet")]
        public string? Description { get; set; }

        //public string ImageUrl { get; set; } = "wwwroot/images/CatDefault.png";

        //[NotMapped]
        //public IFormFile image { get; set; }
        public List<Product>? Products { get; set; }

        public Boolean IsDeleted { get; set; }
    }
}
