using System.ComponentModel.DataAnnotations;

namespace KASHOP.DAL.DTO.Requests
{
    public class AddToCartRequest
    {
        public int ProductId { get; set; }
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
