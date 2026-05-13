using System.ComponentModel.DataAnnotations;

namespace iShopping.Data.Models
{
    public class ProductType
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        public string? Description { get; set; }

        public virtual ICollection<Product>? Products { get; set; }
    }
}
