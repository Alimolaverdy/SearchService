namespace NobParts.SearchService.WorkerService.Models
{
    public class PictureDocumentModel
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; }

        public string ThumbImageUrl { get; set; }

        public string FullSizeImageUrl { get; set; }

        public string Title { get; set; }

        public string AlternateText { get; set; }
    }
}
