using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions
{
    internal class SpecificationAttributeOptionInsertEventStrategy : ISpecificationAttributeOptionEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public SpecificationAttributeOptionInsertEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(SpecificationAttributeOptionDocumentModel specificationAttributeOption, string indexName, int? productId = null)
        {
            await _elasticSearchService.AddSpecificationAttributeOptionToProductAsync(productId.Value, specificationAttributeOption, indexName);
        }

        #endregion
    }
}
