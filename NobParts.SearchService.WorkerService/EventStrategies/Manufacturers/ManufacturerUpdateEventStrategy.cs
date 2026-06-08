using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Manufacturers
{
    internal class ManufacturerUpdateEventStrategy : IManufacturerEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ManufacturerUpdateEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(ManufacturerDocumentModel manufacturer, string indexName, int? productId = null)
        {
            await _elasticSearchService.UpdateManufacturerAsync(manufacturer.Id, manufacturer.Name, indexName);
        }

        #endregion
    }
}
