using iShopping.Data.Models.Base;

namespace iShopping.Data.Models
{
    public class PlannedItem : Item, IItem
    {
        public required decimal PlannedQuantity { get; set; }

        public required bool Acquired { get; set; }
    }
}