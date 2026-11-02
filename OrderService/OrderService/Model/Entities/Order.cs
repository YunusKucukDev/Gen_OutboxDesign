namespace OrderService.Model.Entities
{
    public class Order
    {
        public  int OrderId { get; set; }
        public int BuyerId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public List<OrderItem> OrderItems { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }
}
