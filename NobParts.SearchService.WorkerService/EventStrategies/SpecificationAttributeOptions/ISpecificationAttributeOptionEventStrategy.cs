using NobParts.SearchService.WorkerService.Models;

namespace NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions
{
    public interface ISpecificationAttributeOptionEventStrategy
    {
        Task HandleAsync(SpecificationAttributeOptionDocumentModel specificationAttributeOption, string indexName, int? productId = null);

    }
}
