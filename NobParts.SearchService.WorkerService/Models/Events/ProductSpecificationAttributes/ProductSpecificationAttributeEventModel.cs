namespace NobParts.SearchService.WorkerService.Models.Events.ProductSpecificationAttributes
{
    public class ProductSpecificationAttributeEventModel
    {
        public int? ProductId { get; set; }

        public ProductSpecificationAttributeEventType EventType { get; set; }

        public SpecificationAttributeOptionDocumentModel SpecificationAttributeOption { get; set; }

        public string IndexName { get; set; }

    }
}
