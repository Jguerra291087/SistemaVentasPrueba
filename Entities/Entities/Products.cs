namespace SalesSystem.Domain.Entities
{
    public class Products
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


        public ICollection<ItemSales> ItemSales { get; set; } = new List<ItemSales>();

        public void UpdateStock(int quantity)
        {
            if (Stock - quantity < 0)
            {
                throw new InvalidOperationException($"No hay suficientes existencias del producto. Las existencias disponibles son de: {Stock}");
            }
            Stock -= quantity;
        }

        public bool HasEnoughStock(int quantity) => Stock >= quantity;
    }
}
