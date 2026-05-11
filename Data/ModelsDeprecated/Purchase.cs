namespace iShopping.Data.ModelsDeprecated
{
    public class Purchase
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public Guid CreatedById { get; set; }

        public Guid? ClosedById { get; set; }

        public User CreatedBy { get; set; } = null!;

        public User? ClosedBy { get; set; }

        public ICollection<PlannedItem> PlannedItems { get; set; } = new List<PlannedItem>();

        public ICollection<UnplannedItem> UnplannedItems { get; set; } = new List<UnplannedItem>();
    }
}
