using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;

namespace KASHOP.BLL
{
    public class CartService : ICartService
    {
        private readonly IUnitofWork _unitofWork;
        private const int MaxQuantityPerProducts = 100;
        public CartService(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }


        public async Task<CartResponse> GetCartAsync(string userId, CancellationToken cancellationToken = default)
        {
            var cartItems = await _unitofWork.CartItems.GetAsync(
                filter: c => c.UserId == userId,
                includes: [c => c.Product, c => c.Product.Translations],
                cancellationToken: cancellationToken
                );

            var items = cartItems.OrderBy(c => c.CreateAt).Adapt<List<CartItemResponse>>();
            return new CartResponse { Items = items };
        }

        public async Task<Result<bool>> AddToCartAsync(string userId, AddToCartRequest request, CancellationToken cancellationToken = default)
        {
            var product = await _unitofWork.Products.GetOneAsync(
                filter: p => p.Id == request.ProductId,
                cancellationToken: cancellationToken
                );

            if (product is null)
                return Result<bool>.NotFound(["Product not found"]);

            var cartItem = await _unitofWork.CartItems.GetOneAsync(
                filter: c => c.UserId == userId && c.ProductId == request.ProductId,
                tracked: true,
                cancellationToken: cancellationToken
                );

            var newQuantity = (cartItem?.Quantity ?? 0) + request.Quantity;

            if (newQuantity > MaxQuantityPerProducts)
                return Result<bool>.Validation([$"You can't add more than {MaxQuantityPerProducts} of this product"]);

            if (newQuantity > product.Quantity)
                return Result<bool>.Validation([$"Only {product.Quantity} available in stock"]);

            if (cartItem is null)
            {
                await _unitofWork.CartItems.CreateAsync(new CartItem
                {
                    UserId = userId,
                    ProductId = request.ProductId,
                    Quantity = newQuantity,
                }, cancellationToken);
            }
            else
            {
                cartItem.Quantity = newQuantity;
            }

            await _unitofWork.SaveChangeAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }
}
