using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    internal class ProductRebuildEventStrategy : IProductEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductRebuildEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(List<ProductDocumentModel> products, string indexName)
        {
            await _elasticSearchService.DeleteAllProductsAsync(indexName);
            await _elasticSearchService.CreateProductMappingAsync(indexName);
        }

        #endregion
    }
}
