using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    internal class ProductBulkInsertEventStrategy : IProductEventStrategy
    {

        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductBulkInsertEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(List<ProductDocumentModel> products, string indexName)
        {
            await _elasticSearchService.BulkIndexProductsAsync(products, indexName);
        }

        #endregion
    }
}
