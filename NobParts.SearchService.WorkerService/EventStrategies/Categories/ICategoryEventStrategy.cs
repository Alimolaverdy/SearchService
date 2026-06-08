using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.Categories
{
    public interface ICategoryEventStrategy
    {
        Task HandleAsync(CategoryDocumentModel category, string indexName, int? productId = null);
    }
}
