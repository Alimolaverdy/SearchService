using NobParts.SearchService.WorkerService.Models.Events;
using NobParts.SearchService.WorkerService.Models.Events.ProductManufacturers;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Manufacturers
{
    public class ManufacturerEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductManufacturerEventType, IManufacturerEventStrategy> _strategies;

        #endregion

        #region Ctor

        public ManufacturerEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductManufacturerEventType, IManufacturerEventStrategy>
            {
                {ProductManufacturerEventType.Insert,new ManufacturerInsertEventStrategy(elasticSearchService) },
                {ProductManufacturerEventType.Update,new ManufacturerUpdateEventStrategy(elasticSearchService) },
                {ProductManufacturerEventType.Delete,new ManufacturerDeleteEventStrategy(elasticSearchService) },
                {ProductManufacturerEventType.DeleteProductManufacturer,new ManufacturerDeleteFromProductEventStrategy(elasticSearchService) },
            };
        }

        #endregion

        #region Methods

        public IManufacturerEventStrategy GetStrategy(ProductManufacturerEventType eventType)
        {
            if (_strategies.TryGetValue(eventType, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {eventType.ToString()} is not supported");
        }

        #endregion
    }
}
