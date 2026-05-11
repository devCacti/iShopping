namespace iShopping.Data.ModelsDeprecated
{
    public class Budget
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required int Month { get; set; }

        public required int Year { get; set; }

        public required int MaxValue { get; set; }

        public Guid CreatedById { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public User CreatedBy { get; set; } = null!;

        public User UpdatedBy { get; set; } = null!;
    }
}
