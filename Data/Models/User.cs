using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace iShopping.Data.Models
{
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Name { get; set; }

        [Required, NotNull]
        public string Username { get; set; } = null!;

        [Required, NotNull]
        public string PasswordHash { get; set; } = null!;
        // Não precisa de um campo para o salt sendo que o este campo guarda ambos através do modulo BCrypt

        // Devido à implementação do OnCreating do AppDbContext, não convém definir os campos de chaves estrangeiras para as listas de compras (ShoppingList) aqui
        // Por este motivo não haverá propriedades de navegação aqui.
    }
}
