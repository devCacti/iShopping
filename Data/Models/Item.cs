using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    // O "Item" é uma classe base que não vai servir de estrutura para a base de dados, ou seja, não haverá uma tabela "Itens" na base de dados.
    // É apenas uma classe base para as classes "PlannedItem" e "UnplannedItem".
    public abstract class Item
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public decimal QuantityObtained { get; set; } = 0m;

        [Required]
        public decimal UnitPrice { get; set; } = 0m;

        public Guid ShoppingListId { get; set; }

        [Required, NotNull]
        [ForeignKey(nameof(ShoppingListId))]
        public virtual ShoppingList ShoppingList { get; set; } = null!;

        // Foreign Keys
        public Guid ProductId { get; set; }

        [Required, NotNull]
        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}
