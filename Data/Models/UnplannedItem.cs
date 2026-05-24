using iShopping.Data.Models.Base;

namespace iShopping.Data.Models
{
    public class UnplannedItem : Item, IItem
    {
        public string? Notes { get; set; }
    }
}