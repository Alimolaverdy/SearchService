using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.Pictures
{
    public interface IPictureEventStrategy
    {
        Task HandleAsync(PictureDocumentModel pciture, string indexName);

    }
}
