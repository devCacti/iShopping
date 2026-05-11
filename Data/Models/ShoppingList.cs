using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    public class ShoppingList
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, NotNull]
        public string Name { get; set; } = string.Empty;

        [Required, NotNull]
        public bool IsClosed { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ClosedAt { get; set; } = DateTime.UtcNow;


        // -- FOREIGN KEYS --
        public Guid CreatedById { get; set; }   // Campo obrigatório
        public Guid? UpdatedById { get; set; }  // Campo opcional
        public Guid? ClosedById { get; set; }   // Campo opcional, pode nunca ter sido fechado

        // Propriedades de navegação (Lazy Loading)
        [Required]
        [ForeignKey(nameof(CreatedById))]
        public virtual User CreatedBy { get; set; } = null!;


        [ForeignKey(nameof(UpdatedById))]
        public virtual User? UpdatedBy { get; set; } = null!;


        [ForeignKey(nameof(ClosedById))]
        public virtual User? ClosedBy { get; set; } = null!;

        public virtual ICollection<PlannedItem>? PlannedItems { get; set; }
        public virtual ICollection<UnplannedItem>? UnplannedItems { get; set; }
    }
}
