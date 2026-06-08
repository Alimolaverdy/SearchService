using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Pictures
{
    public class PictureInsertEventStrategy : IPictureEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public PictureInsertEventStrategy(ElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
        }

        #endregion

        #region Methods

        public Task HandleAsync(PictureDocumentModel pciture, string indexName)
        {
            return Task.CompletedTask;
        }

        #endregion
    }
}
