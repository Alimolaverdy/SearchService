using NobParts.SearchService.WorkerService.Models.Events.ProductPictures;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Pictures
{
    public class PictureEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductPictureEventType, IPictureEventStrategy> _strategies;

        #endregion

        #region Ctor

        public PictureEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductPictureEventType, IPictureEventStrategy>
            {
                //{EventType.Insert,new PictureInsertEventStrategy(elasticSearchService) },
                {ProductPictureEventType.Update,new PictureUpdateEventStrategy(elasticSearchService) },
                {ProductPictureEventType.Delete,new PictureDeleteEventStrategy(elasticSearchService) },
            };
        }

        #endregion

        #region Methods

        public IPictureEventStrategy GetStrategy(ProductPictureEventType productEvent)
        {
            if (_strategies.TryGetValue(productEvent, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {productEvent.ToString()} is not supported");
        }

        #endregion
    }
}
