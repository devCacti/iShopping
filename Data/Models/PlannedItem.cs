namespace iShopping.Data.Models
{
    public class PlannedItem
    {
        public Guid Id { get; set; }

        public Guid PurchaseId { get; set; }

        public Guid ArticleId { get; set; }

        public decimal PlannedQuantity { get; set; }

        public decimal AcquiredQuantity { get; set; }

        public decimal UnitPrice { get; set; }

        public bool Acquired { get; set; }

        public Guid CreatedById { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public Purchase Purchase { get; set; } = null!;

        public Item Item { get; set; } = null!;

        public User CreatedBy { get; set; } = null!;

        public User UpdatedBy { get; set; } = null!;
    }
}
