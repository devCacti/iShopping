using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        [Required]
        public string MeasurementUnit { get; set; } = "unid.";

        public string? Description { get; set; }

        public Guid ProductTypeId { get; set; }

        [Required]
        [ForeignKey(nameof(ProductTypeId))]
        public virtual ProductType ProductType { get; set; } = null!;

        public string ProductTypeName => ProductType?.Name ?? "N/A";
    }
}