using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.Manufacturers
{
    public interface IManufacturerEventStrategy
    {
        Task HandleAsync(ManufacturerDocumentModel manufacturer, string indexName, int? productId = null);
    }
}
