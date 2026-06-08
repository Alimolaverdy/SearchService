using NobParts.SearchService.WorkerService.Models.Events;
using NobParts.SearchService.WorkerService.Models.Events.Products;

namespace NobParts.SearchService.WorkerService.Models
{
    public class ProductEventModel
    {
        public ProductEventType EventType { get; set; }

        public List<ProductDocumentModel> Products { get; set; }

        public string IndexName { get; set; }
    }
}
