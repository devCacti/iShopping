namespace iShopping.Data.ModelsDeprecated
{
    public class Item
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public Guid ItemTypeId { get; set; }

        public ItemType ItemType { get; set; } = null!;

        public ICollection<PlannedItem> PlannedItems { get; set; } = new List<PlannedItem>();

        public ICollection<UnplannedItem> UnplannedItems { get; set; } = new List<UnplannedItem>();
    }
}
