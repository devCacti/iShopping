using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models
{
    public class Budget
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public required string Name { get; set; }

        public required int Month { get; set; }

        public required int Year { get; set; }

        public required decimal MaxValue { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid CreatedById { get; set; }

        public Guid? UpdatedById { get; set; }

        [Required]
        [ForeignKey(nameof(CreatedById))]
        public virtual User CreatedBy { get; set; } = null!;

        [ForeignKey(nameof(UpdatedById))]
        public virtual User? UpdatedBy { get; set; }
    }
}