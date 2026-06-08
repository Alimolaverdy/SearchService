using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Manufacturers
{
    internal class ManufacturerDeleteEventStrategy : IManufacturerEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public ManufacturerDeleteEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public async Task HandleAsync(ManufacturerDocumentModel manufacturer, string indexName, int? productId = null)
        {
            await _elasticSearchService.DeleteManufacturerAsync(manufacturer.Id, indexName);
        }

        #endregion
    }
}
