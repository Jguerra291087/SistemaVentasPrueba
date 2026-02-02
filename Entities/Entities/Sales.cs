namespace SalesSystem.Domain.Entities
{
    public class Sales
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;
        public ICollection<ItemSales> Items { get; set; } = new List<ItemSales>();
    

        public void TotalSales()
        {
            Total = Items.Sum(item => item.LineTotal);
        }
    }
}
