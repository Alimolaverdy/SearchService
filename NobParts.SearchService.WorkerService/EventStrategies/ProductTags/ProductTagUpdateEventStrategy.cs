using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.ProductTags
{
    internal class ProductTagUpdateEventStrategy : IProductTagEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ProductTagUpdateEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(ProductTagDocumentModel productTag, string indexName)
        {
            await _elasticSearchService.UpdateProductTagAsync(productTag.Id, productTag.Name);
        }

        #endregion
    }
}
