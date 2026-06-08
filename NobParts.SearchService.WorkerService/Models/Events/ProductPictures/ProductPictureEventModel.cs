namespace NobParts.SearchService.WorkerService.Models.Events.ProductPictures
{
    public class ProductPictureEventModel
    {
        public int? ProductId { get; set; }

        public ProductPictureEventType EventType { get; set; }

        public PictureDocumentModel Picture { get; set; }

        public string IndexName { get; set; }

    }
}
