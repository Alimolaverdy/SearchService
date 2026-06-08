using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.ProductTags
{
    public interface IProductTagEventStrategy
    {
        Task HandleAsync(ProductTagDocumentModel productTag, string indexName);
    }
}
