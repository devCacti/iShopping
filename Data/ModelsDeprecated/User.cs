namespace iShopping.Data.ModelsDeprecated
{
    public class User
    {
        public Guid Id { get; set; }

        public required string Username { get; set; }

        public required string PasswordHash { get; set; }

        public required string Name { get; set; }

        public ICollection<Budget> CreatedBudgets { get; set; } = new List<Budget>();

        public ICollection<Budget> UpdatedBudgets { get; set; } = new List<Budget>();

        public ICollection<Purchase> CreatedPurchases { get; set; } = new List<Purchase>();

        public ICollection<Purchase> ClosedPurchases { get; set; } = new List<Purchase>();

        public ICollection<PlannedItem> CreatedPlannedItems { get; set; } = new List<PlannedItem>();

        public ICollection<PlannedItem> UpdatedPlannedItems { get; set; } = new List<PlannedItem>();
    }
}
