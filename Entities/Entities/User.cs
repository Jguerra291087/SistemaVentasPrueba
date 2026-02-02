namespace SalesSystem.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public ICollection<Sales> Sales { get; set; } = new List<Sales>();
    }
}
