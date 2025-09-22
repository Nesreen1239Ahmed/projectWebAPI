using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectWebAPI.Models
{
    [Table("Order")]
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [DataType(DataType.Date)]  
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]  
        public DateTime OrderDate { get; set; }

        public List<OrderItem>? OrderItems { get; set; }

        // --------------------------------------------

        [ForeignKey("User")]
        public string ApplicationUserId { get; set; }

        public ApplicationUser? User { get; set; }

        // --------------------------------------------

        [ForeignKey("Shipment")]
        public int? ShipmentId { get; set; }

        public Shipment? Shipment { get; set; }
    }
}
