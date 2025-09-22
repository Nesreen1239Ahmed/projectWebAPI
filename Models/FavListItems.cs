using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace ProjectWebAPI.Models
{
    public class FavListItems
    {

        public int Id { get; set; }

        [ForeignKey("favList")]
        public int favlistId { get; set; }
        public FavList? FavList { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
