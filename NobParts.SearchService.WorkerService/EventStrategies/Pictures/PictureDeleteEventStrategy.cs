using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Pictures
{
    public class PictureDeleteEventStrategy : IPictureEventStrategy
    {
        #region Fields

        private readonly ElasticSearchService _elasticSearchService;

        #endregion

        #region Ctor

        public PictureDeleteEventStrategy(ElasticSearchService elasticSearchService)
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
