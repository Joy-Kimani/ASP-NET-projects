using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace withEFCore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderPlaced { get; set; } 

        public DateTime? OrderFulfilled { get; set; }

        public int CustomerId {get; set;}

        public Customer Customer { get; set; } = null!;

        public ICollection<OrderDetail> OrdersDetails {get; set;} = null!;
    }
}