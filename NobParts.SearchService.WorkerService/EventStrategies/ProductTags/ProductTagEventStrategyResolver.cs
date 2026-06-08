using NobParts.SearchService.WorkerService.Models.Events.ProductTags;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.ProductTags
{
    public class ProductTagEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductTagEventType, IProductTagEventStrategy> _strategies;

        #endregion

        #region Ctor

        public ProductTagEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductTagEventType, IProductTagEventStrategy>
            {
                //{EventType.Insert,new ProductTagInsertEventStrategy(elasticSearchService) },
                {ProductTagEventType.Update,new ProductTagUpdateEventStrategy(elasticSearchService) },
                {ProductTagEventType.Delete,new ProductTagDeleteEventStrategy(elasticSearchService) },
            };
        }

        #endregion

        #region Methods

        public IProductTagEventStrategy GetStrategy(ProductTagEventType productEvent)
        {
            if (_strategies.TryGetValue(productEvent, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {productEvent.ToString()} is not supported");
        }

        #endregion
    }
}