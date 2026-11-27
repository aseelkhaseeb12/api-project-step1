using KASHOP.BLL.Common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;

namespace KASHOP.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repository;
        public CategoryService(IGenericRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _repository.GetAsync(
                includes: [c => c.Translations],
                cancellationToken: cancellationToken
            );
            return categories.Adapt<List<CategoryResponse>>();
        }

        public async Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _repository.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                cancellationToken: cancellationToken
                );

            if (category is null)
                return Result<CategoryResponse>.NotFound(["Category Not Found"]);

            return Result<CategoryResponse>.Success(category.Adapt<CategoryResponse>());
        }

        public async Task<Result<bool>> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must include 'en' and 'ar' exactly once"]);

            var names = request.Translations.Select(t => t.Name.ToLower()).ToList();

            var existing = await _repository.GetOneAsync(
                cancellationToken: cancellationToken,
                filter: c => c.Translations.Any(t => names.Contains(t.Name.ToLower()))
            );

            if (existing is not null)
                return Result<bool>.Conflict(["a category with this name already exists"]);

            var category = request.Adapt<Category>();
            await _repository.CreateAsync(category, cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> UpdateAsync(int id, CategoryRequest request, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(["Translation must include 'en' and 'ar' exactly once"]);

            var category = await _repository.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (category is null)
                return Result<bool>.NotFound(["Category Not Found"]);

            var names = request.Translations.Select(t => t.Name.ToLower()).ToList();
            var duplicate = await _repository.GetOneAsync(
                cancellationToken: cancellationToken,
                filter: c => c.Id != id && c.Translations.Any(t => names.Contains(t.Name.ToLower()))
            );

            if (duplicate is not null)
                return Result<bool>.Conflict(["A category with this name already exists"]);

            category.Status = request.Status;

            foreach (var translation in request.Translations)
            {
                var existingTranslation = category.Translations.FirstOrDefault(t => t.Language == translation.Language);
                existingTranslation.Name = translation.Name;
            }

            await _repository.UpdateAsync(category, cancellationToken);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _repository.GetOneAsync(
                filter: c => c.Id == id,
                cancellationToken: cancellationToken
            );

            if (category is null)
                return Result<bool>.NotFound(["Category Not Found"]);

            var hasProducts = await _repository.GetOneAsync(c => c.Id == id && c.Products.Any());

            if (hasProducts is not null)
                return Result<bool>.Conflict(["can't delete category that has products"]);

            await _repository.RemoveAsync(category, cancellationToken);

            return Result<bool>.Success(true);
        }

        private static bool AreTranslationsValid(List<CategoryTranslationRequest> translations)
        {
            var languages = translations.Select(x => x.Language).ToList();

            if (languages.Distinct().Count() != languages.Count()) return false;

            return languages.Count == SupportedLanguages.Languages.Length &&
                SupportedLanguages.Languages.All(lang => languages.Contains(lang));
        }
    }
}
