using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    public class ProductType
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, NotNull]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Propriedades de navegação (Lazy Loading)
        public virtual ICollection<Product>? Products { get; set; }
    }
}
