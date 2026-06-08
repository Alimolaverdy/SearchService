using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions
{
    public class SpecificationAttributeOptionUpdateEventStrategy : ISpecificationAttributeOptionEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public SpecificationAttributeOptionUpdateEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(SpecificationAttributeOptionDocumentModel specificationAttributeOption, string indexName, int? productId = null)
        {
            await _elasticSearchService.UpdateSpecificationAttributeOptionAsync(specificationAttributeOption.Id, specificationAttributeOption.Name, indexName);
        }

        #endregion
    }
}
