using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iShopping.Data.Models
{
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Name { get; set; }

        [Required]
        public required string Username { get; set; }

        [Required]
        public required string PasswordHash { get; set; }


        [InverseProperty(nameof(Budget.CreatedBy))]
        public virtual ICollection<Budget>? CreatedBudgets { get; set; }

        [InverseProperty(nameof(Budget.UpdatedBy))]
        public virtual ICollection<Budget>? EditedBudgets { get; set; }


        [InverseProperty(nameof(ShoppingList.CreatedBy))]
        public virtual ICollection<ShoppingList>? CreatedShoppingLists { get; set; }

        [InverseProperty(nameof(ShoppingList.UpdatedBy))]
        public virtual ICollection<ShoppingList>? EditedShoppingLists { get; set; }
    }
}