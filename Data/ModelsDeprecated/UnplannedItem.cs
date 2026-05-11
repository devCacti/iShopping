namespace iShopping.Data.ModelsDeprecated
{
    public class UnplannedItem
    {
        public Guid Id { get; set; }

        public Guid PurchaseId { get; set; }

        public Guid ItemId { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string? Notes { get; set; }

        public Guid CreatedById { get; set; }

        public DateTime CreatedAt { get; set; }

        public Purchase Purchase { get; set; } = null!;

        public Item Item { get; set; } = null!;

        public User CreatedBy { get; set; } = null!;
    }
}
