using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ProjectWebAPI.Models
{
    public class FavList
    {


        public int Id { get; set; }



        //Relations

        [ForeignKey("user")]
        public int userId { get; set; }
        public required ApplicationUser user { get; set; }
        [JsonIgnore]
        public List<FavListItems> ?FavListItems { get; set; }
    }
}
