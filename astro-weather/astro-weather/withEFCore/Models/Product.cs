using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace withEFCore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 1000, ErrorMessage = "Price must be between 0.01 and 1000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }
}