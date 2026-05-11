using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    public class Budget
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, NotNull]
        public string Name { get; set; } = string.Empty;

        [Required, NotNull]
        public int Month { get; set; }

        [Required, NotNull]
        public int Year { get; set; }

        [Required, NotNull]
        public decimal MaxValue { get; set; }

        // Foreign Keys
        public Guid CreatedByUserId { get; set; }

        [Required, NotNull]
        [ForeignKey(nameof(CreatedByUserId))]
        public virtual User CreatedByUser { get; set; } = null!;
    }
}
