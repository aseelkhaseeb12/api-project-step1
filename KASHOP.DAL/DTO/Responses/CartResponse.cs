namespace KASHOP.DAL.DTO.Responses
{
    public class CartResponse
    {
        public List<CartItemResponse> Items { get; set; } = [];
        public int TotalItems => Items.Sum(i => i.Quantity);
        public decimal TotalPrice => Items.Sum(i => i.LineTotal);
    }
}
