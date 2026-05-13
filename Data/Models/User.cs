using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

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
    }
}