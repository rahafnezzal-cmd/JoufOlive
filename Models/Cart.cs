namespace JoufOlive.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public string CustomerId { get; set; } = string.Empty;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}