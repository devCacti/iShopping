using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models.Base
{
    /// <summary>
    /// O <see cref="Item"/> é uma classe base que não vai servir de estrutura para a 
    /// base de dados, ou seja, não haverá uma tabela "Itens" na base de dados.
    /// É apenas uma classe base para as classes <see cref="PlannedItem"/> e <see cref="UnplannedItem"/>.
    /// </summary>
    
    public interface IItem
    {
        Guid Id { get; set; }
        decimal Quantity { get; set; }
        decimal UnitPrice { get; set; }
        Guid ShoppingListId { get; set; }
        Guid ProductId { get; set; }
        ShoppingList ShoppingList { get; set; }
        Product Product { get; set; }
    }

    public abstract class Item : IItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public required decimal Quantity { get; set; }

        public required decimal UnitPrice { get; set; }

        public Guid ShoppingListId { get; set; }

        public Guid ProductId { get; set; }

        [Required]
        [ForeignKey(nameof(ShoppingListId))]
        public virtual ShoppingList ShoppingList { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}