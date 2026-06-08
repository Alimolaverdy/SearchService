namespace NobParts.SearchService.WorkerService.Models.Events.Products
{
    public enum ProductEventType
    {
        Insert = 1,

        Update,

        Delete,

        BulkInsert,

        RebuildIndex
    }
}
