namespace NobParts.SearchService.WorkerService.Models
{
    public class ManufacturerDocumentModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Published { get; set; }

        public bool Deleted { get; set; }

        public int DisplayOrder { get; set; }

    }
}
