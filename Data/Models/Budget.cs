namespace iShopping.Data.Models
{
    public class Budget
    {
        public Guid Id { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public decimal MaxValue { get; set; }

        public Guid CreatedById { get; set; }

        public Guid UpdatedById { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public User CreatedBy { get; set; } = null!;

        public User UpdatedBy { get; set; } = null!;
    }
}
