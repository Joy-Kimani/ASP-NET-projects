using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace withEFCore.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string? Address {get; set;}

        public string? Phone { get; set; }

        public ICollection<Order> Orders{get; set;} = null!;
    }
}