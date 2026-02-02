namespace SalesSystem.Domain.Entities
{
    public class ItemSales
    {
        public Guid Id { get; set; }
        public Guid SaleId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public Products Product { get; set; }  = null!;
        public Sales Sale { get; set; } = null!;
    }
}
