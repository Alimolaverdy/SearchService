using NobParts.SearchService.WorkerService.Models.Events;
using NobParts.SearchService.WorkerService.Models.Events.Products;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    public class ProductEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductEventType, IProductEventStrategy> _strategies;

        #endregion

        #region Ctor

        public ProductEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductEventType, IProductEventStrategy>
            {
                {ProductEventType.Insert,new ProductInsertEventStrategy(elasticSearchService) },
                {ProductEventType.Update,new ProductUpdateEventStrategy(elasticSearchService) },
                {ProductEventType.Delete,new ProductDeleteEventStrategy(elasticSearchService) },
                {ProductEventType.BulkInsert,new ProductBulkInsertEventStrategy(elasticSearchService) },
                {ProductEventType.RebuildIndex,new ProductRebuildEventStrategy(elasticSearchService) }
            };
        }

        #endregion

        #region Methods

        public IProductEventStrategy GetStrategy(ProductEventType productEvent)
        {
            if (_strategies.TryGetValue(productEvent, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {productEvent.ToString()} is not supported");
        }

        #endregion
    }
}
