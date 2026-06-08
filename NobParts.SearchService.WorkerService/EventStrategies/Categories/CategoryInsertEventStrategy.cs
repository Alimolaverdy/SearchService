using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Categories
{
    internal class CategoryInsertEventStrategy : ICategoryEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;


        #endregion

        #region Ctor

        public CategoryInsertEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(CategoryDocumentModel category, string indexName, int? productId = null)
        {
            await _elasticSearchService.AddCategoryToProduct(productId.Value, category, indexName);
        }

        #endregion
    }
}
