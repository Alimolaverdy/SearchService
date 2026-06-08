using NobParts.SearchService.WorkerService.Models.Events.ProductCategories;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.EventStrategies.Categories
{
    public class CategoryEventStrategyResolver
    {
        #region Fields

        private readonly Dictionary<ProductCategoryEventType, ICategoryEventStrategy> _strategies;

        #endregion

        #region Ctor

        public CategoryEventStrategyResolver(ElasticSearchService elasticSearchService)
        {
            _strategies = new Dictionary<ProductCategoryEventType, ICategoryEventStrategy>
            {
                {ProductCategoryEventType.Insert,new CategoryInsertEventStrategy(elasticSearchService) },
                {ProductCategoryEventType.Update,new CategoryUpdateEventStrategy(elasticSearchService) },
                {ProductCategoryEventType.Delete,new CategoryDeleteEventStrategy(elasticSearchService) },
                {ProductCategoryEventType.DeleteProductCategory,new CategoryDeleteFromProductEventStrategy(elasticSearchService) },
            };
        }

        #endregion

        #region Methods

        public ICategoryEventStrategy GetStrategy(ProductCategoryEventType eventType)
        {
            if (_strategies.TryGetValue(eventType, out var strategy))
                return strategy;

            throw new NotSupportedException($"Product Event {eventType.ToString()} is not supported");
        }

        #endregion
    }
}
