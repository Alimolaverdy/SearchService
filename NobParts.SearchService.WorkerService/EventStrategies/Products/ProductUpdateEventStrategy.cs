using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    internal class ProductUpdateEventStrategy : IProductEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductUpdateEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(List<ProductDocumentModel> products, string indexName)
        {
            foreach (var product in products)
            {
                if (product != null)
                    await _elasticSearchService.UpdateProductAsync(product, indexName);
            }
        }

        #endregion
    }
}