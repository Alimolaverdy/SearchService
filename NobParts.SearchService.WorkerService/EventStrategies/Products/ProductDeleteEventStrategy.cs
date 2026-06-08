using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    public class ProductDeleteEventStrategy : IProductEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductDeleteEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(List<ProductDocumentModel> products, string indexName)
        {
            foreach (var product in products)
                await _elasticSearchService.DeleteProductAsync(product.Id, indexName);
        }

        #endregion
    }
}
