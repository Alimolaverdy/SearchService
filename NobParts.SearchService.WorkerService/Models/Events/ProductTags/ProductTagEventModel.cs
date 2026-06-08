namespace NobParts.SearchService.WorkerService.Models.Events.ProductTags
{
    public class ProductTagEventModel
    {
        public ProductTagEventType EventType { get; set; }

        public ProductTagDocumentModel ProductTag { get; set; }

        public string IndexName { get; set; }

    }
}
