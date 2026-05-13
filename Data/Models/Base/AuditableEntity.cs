using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models.Base
{
    /// <summary>
    /// Base entity that provides auditing metadata such as creation and 
    /// modification timestamps and the users responsible for those actions.
    /// </summary>
    public abstract class AuditableEntity
    {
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
