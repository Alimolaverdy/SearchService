using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.ProductTags
{
    internal class ProductTagDeleteEventStrategy : IProductTagEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductTagDeleteEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(ProductTagDocumentModel productTag, string indexName)
        {
            await _elasticSearchService.DeleteProductTagAsync(productTag.Id);
        }

        #endregion
    }
}
