using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace iShopping.Data.Models
{
    public class PlannedItem : Item
    {
        [Required, NotNull]
        public decimal PlannedQuantity { get; set; } = 0m;

        [Required, NotNull]
        public bool Acquired { get; set; } = false;

    }
}
