using NobParts.SearchService.WorkerService.Models.Events;
using NobParts.SearchService.WorkerService.Models.Events.ProductSpecificationAttributes;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions
{
    public class SpecificationAttributeOptionEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductSpecificationAttributeEventType, ISpecificationAttributeOptionEventStrategy> _strategies;

        #endregion

        #region Ctor

        public SpecificationAttributeOptionEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductSpecificationAttributeEventType, ISpecificationAttributeOptionEventStrategy>
            {
                {ProductSpecificationAttributeEventType.Update,new SpecificationAttributeOptionUpdateEventStrategy(elasticSearchService) },
                {ProductSpecificationAttributeEventType.Delete,new SpecificationAttributeOptionDeleteEventStrategy(elasticSearchService) },
                {ProductSpecificationAttributeEventType.DeleteProductSpecificationAttribute,new SpecificationAttributeOptionDeleteFromProductEventStrategy(elasticSearchService) },
                {ProductSpecificationAttributeEventType.Insert,new SpecificationAttributeOptionInsertEventStrategy(elasticSearchService) },
            };
        }

        #endregion

        #region Methods

        public ISpecificationAttributeOptionEventStrategy GetStrategy(ProductSpecificationAttributeEventType productSpecificationAttributeEvent)
        {
            if (_strategies.TryGetValue(productSpecificationAttributeEvent, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {productSpecificationAttributeEvent.ToString()} is not supported");
        }

        #endregion
    }
}