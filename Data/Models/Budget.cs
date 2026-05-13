using iShopping.Data.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace iShopping.Data.Models
{
    public class Budget : AuditableEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        public required int Month { get; set; }

        public required int Year { get; set; }

        public required decimal MaxValue { get; set; }
    }
}