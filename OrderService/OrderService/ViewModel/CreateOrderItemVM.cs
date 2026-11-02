namespace OrderService.ViewModel
{
    public class CreateOrderItemVM
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}