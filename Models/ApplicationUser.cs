using Microsoft.AspNetCore.Identity;

namespace ProjectWebAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public List<Shipment>? Shipments { get; set; }

        public List<Order>? Orders { get; set; }

        public List<Comment>? Comments { get; set; }



        //Nesreen
        public string Address { get; set; }
        public string? profileImageURL { get; set; } //optional

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool? IsDeleted { get; set; }

       // Relationships
        //public List<Order> Orders { get; set; }
        public List<Comment> Comment { get; set; }


    }
}
