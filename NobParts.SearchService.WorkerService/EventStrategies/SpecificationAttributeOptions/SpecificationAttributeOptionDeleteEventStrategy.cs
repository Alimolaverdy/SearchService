using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions
{
    internal class SpecificationAttributeOptionDeleteEventStrategy : ISpecificationAttributeOptionEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public SpecificationAttributeOptionDeleteEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(SpecificationAttributeOptionDocumentModel specificationAttributeOption, string indexName, int? productId = null)
        {
            await _elasticSearchService.DeleteSpecificationAttributeOptionAsync(specificationAttributeOption.Id, indexName);
        }

        #endregion
    }
}
