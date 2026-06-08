namespace NobParts.SearchService.WorkerService.Models.Events.ProductManufacturers
{
    public class ProductManufacturerEventModel
    {
        public int? ProductId { get; set; }

        public ProductManufacturerEventType EventType { get; set; }

        public ManufacturerDocumentModel Manufacturer { get; set; }

        public string IndexName { get; set; }

    }
}
