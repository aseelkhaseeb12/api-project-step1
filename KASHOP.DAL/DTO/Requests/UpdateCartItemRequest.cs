using System.ComponentModel.DataAnnotations;

namespace KASHOP.DAL.DTO.Requests
{
    public class UpdateCartItemRequest
    {
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
