using KASHOP.BLL.Common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.Extensions.Logging;

namespace KASHOP.BLL
{
    public class ProductService : IProductService
    {
        private readonly IFileService _fileService;
        private readonly ILogger<ProductService> _logger;
        private readonly IUnitofWork _unitofWork;

        public ProductService(IFileService fileService, ILogger<ProductService> logger, IUnitofWork unitofWork)
        {
            _fileService = fileService;
            _logger = logger;
            _unitofWork = unitofWork;
        }

        public async Task<List<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _unitofWork.Products.GetAsync(
                includes: [p => p.Translations, p => p.Category.Translations],
                cancellationToken: cancellationToken
            );

            return products.Adapt<List<ProductResponse>>();
        }

        public async Task<Result<ProductResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _unitofWork.Products.GetOneAsync(
                filter: p => p.Id == id,
                includes: [p => p.Translations, p => p.Category.Translations],
                cancellationToken: cancellationToken
            );

            if (product is null)
                return Result<ProductResponse>.NotFound(["Product Not Found"]);

            return Result<ProductResponse>.Success(product.Adapt<ProductResponse>());
        }

        public async Task<Result<bool>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must include 'en' and 'ar' exactly once"]);

            if (!await CategoryExistsAsync(request.CategoryId, cancellationToken))
                return Result<bool>.Validation([$"Category with id {request.CategoryId} does not exist"]);

            if (request.MainImage is null)
                return Result<bool>.Validation(["Main image is required"]);

            var ImageName = await _fileService.UploadAsync(request.MainImage, cancellationToken);
            if (ImageName is null)
                return Result<bool>.Validation(["Image must be jpg, jpeg, png, or webp and less 2MB"]);

            var product = request.Adapt<Product>();
            product.MainImage = ImageName;

            try
            {
                await _unitofWork.Products.CreateAsync(product, cancellationToken);
                await _unitofWork.SaveChangeAsync(cancellationToken);
            }
            catch
            {
                _fileService.Delete(ImageName);
                throw;
            }
            return Result<bool>.Success(true);
        }
        public async Task<Result<bool>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must include 'en' and 'ar' exactly once"]);

            if (!await CategoryExistsAsync(request.CategoryId, cancellationToken))
                return Result<bool>.Validation([$"Category with id {request.CategoryId} does not exist"]);

            var product = await _unitofWork.Products.GetOneAsync(
                filter: p => p.Id == id,
                includes: [p => p.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (product is null)
                return Result<bool>.NotFound(["Product Not Found"]);

            string? oldImage = null;

            if (request.MainImage is not null)
            {
                var newImage = await _fileService.UploadAsync(request.MainImage, cancellationToken);
                if (newImage is null)
                    return Result<bool>.Validation(["Image must be jpg, jpeg, png, or webp and less 2MB"]);
                oldImage = product.MainImage;

                product.MainImage = newImage;
            }

            product.Price = request.Price;
            product.Discount = request.Discount;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;

            var names = request.Translations.Select(t => t.Name.ToLower()).ToList();

            var duplicate = await _unitofWork.Products.GetOneAsync(
                filter: p => p.Id != id && p.Translations.Any(t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );

            if (duplicate is not null)
                return Result<bool>.Conflict(["A product with this name already exists"]);

            foreach (var translation in request.Translations)
            {
                var existingTranslation = product.Translations.FirstOrDefault(t => t.Language == translation.Language);
                existingTranslation.Name = translation.Name;
            }

            try
            {
                _unitofWork.Products.Update(product);
                await _unitofWork.SaveChangeAsync(cancellationToken);
            }
            catch
            {
                _fileService.Delete(product.MainImage);
                throw;
            }

            if (oldImage is not null)
                _fileService.Delete(oldImage);

            return Result<bool>.Success(true);
        }
        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _unitofWork.Products.GetOneAsync(
                filter: p => p.Id == id,
                cancellationToken: cancellationToken
            );

            if (product is null)
                return Result<bool>.NotFound(["Product Not Found"]);

            var imageName = product.MainImage;

            _unitofWork.Products.Remove(product);
            await _unitofWork.SaveChangeAsync(cancellationToken);
            _fileService.Delete(imageName);

            _logger.LogInformation("Deleteing product {ProductId}", id);

            return Result<bool>.Success(true);
        }
        private async Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            var category = await _unitofWork.Categories.GetOneAsync(
                filter: c => c.Id == categoryId,
                cancellationToken: cancellationToken
            );

            return category is not null;
        }
        private static bool AreTranslationsValid(List<ProductTranslationRequest> translations)
        {
            var languages = translations.Select(x => x.Language).ToList();

            if (languages.Distinct().Count() != languages.Count()) return false;

            return languages.Count == SupportedLanguages.Languages.Length &&
                SupportedLanguages.Languages.All(lang => languages.Contains(lang));
        }
    }
}
