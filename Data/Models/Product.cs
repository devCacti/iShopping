using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, NotNull]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid ProductTypeId { get; set; }

        [Required, NotNull]
        [ForeignKey(nameof(ProductTypeId))]
        public virtual ProductType ProductType { get; set; } = null!;
    }
}
