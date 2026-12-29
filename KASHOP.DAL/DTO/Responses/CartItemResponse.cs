namespace KASHOP.DAL.DTO.Responses
{
    public class CartItemResponse
    {
        public string Name { get; set; }
        public string MainImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
        public bool IsAvailable => AvailableQuantity > Quantity;
    }
}
