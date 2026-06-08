using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.Products
{
    public interface IProductEventStrategy
    {
        Task HandleAsync(List<ProductDocumentModel> products, string indexName);
    }
}
