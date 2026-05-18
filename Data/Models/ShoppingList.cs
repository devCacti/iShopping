using iShopping.Data.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models
{
    public class ShoppingList : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        public DateTime? ClosedAt { get; set; }

        public Guid? ClosedById { get; set; }

        [ForeignKey(nameof(ClosedById))]
        public virtual User? ClosedBy { get; set; }

        public ICollection<PlannedItem> PlannedItems { get; set; } = [];

        public ICollection<UnplannedItem> UnplannedItems { get; set; } = [];

        public bool IsClosed => ClosedAt != null && ClosedById != null;
    }
}