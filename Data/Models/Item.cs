namespace iShopping.Data.Models
{
    public class Item
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required Guid ItemTypeId { get; set; }

        public ItemType ItemType { get; set; } = null!;

        public ICollection<PlannedItem> PlannedItems { get; set; } = new List<PlannedItem>();

        public ICollection<UnplannedItem> UnplannedItems { get; set; } = new List<UnplannedItem>();

        public string ItemTypeName => ItemType?.Name ?? "<Unknown>";
    }
}
