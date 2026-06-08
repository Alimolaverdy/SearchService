namespace NobParts.SearchService.WorkerService.Models
{
    public record ProductTagDocumentModel
    {
        public int? ProductId { get; set; }

        public int Id { get; set; }

        public string Name { get; set; }

    }
}
