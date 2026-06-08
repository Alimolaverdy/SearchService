namespace NobParts.SearchService.WorkerService.Models.Events.Products
{
    public class ProductEventModel
    {
        public ProductEventType EventType { get; set; }

        public List<ProductDocumentModel> Products { get; set; }

        public string IndexName { get; set; }

    }
}
