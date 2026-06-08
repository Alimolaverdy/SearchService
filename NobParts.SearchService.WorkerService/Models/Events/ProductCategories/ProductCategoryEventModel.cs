namespace NobParts.SearchService.WorkerService.Models.Events.ProductCategories
{
    public class ProductCategoryEventModel
    {
        public int? ProductId { get; set; }

        public ProductCategoryEventType EventType { get; set; }

        public CategoryDocumentModel Category { get; set; }

        public string IndexName { get; set; }
    }
}
