namespace iShopping.Data.ModelsDeprecated
{
    public class ItemEntry
    {
        public Guid Id { get; set; }

        public Guid PurchaseId { get; set; }

        public Guid ItemId { get; set; }

        public Guid CreatedById { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal UnitPrice { get; set; }

        public Purchase Purchase { get; set; } = null!;

        public Item Item { get; set; } = null!;

        public User CreatedBy { get; set; } = null!;
    }

    public class PlannedItemV2
    {
        public Guid Id { get; set; }

        public Guid ItemEntryId { get; set; }

        public decimal PlannedQuantity { get; set; }

        public decimal AcquiredQuantity { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime UpdatedAt { get; set; }

        public User UpdatedBy { get; set; } = null!;

        public ItemEntry ItemEntry { get; set; } = null!;
    }

    public class UnplannedItemV2
    {
        public Guid Id { get; set; }

        public Guid ItemEntryId { get; set; }

        public decimal Quantity { get; set; }

        public string? Notes { get; set; }

        public ItemEntry ItemEntry { get; set; } = null!;
    }
}
