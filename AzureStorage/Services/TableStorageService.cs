using Azure;
using Azure.Data.Tables;
using AzureStorage.Data;

namespace AzureStorage.Services
{
    public class TableStorageService : ITableStorageService
    {
        public const string TableName = "Attendee";
        private readonly IConfiguration _configuration;
        private readonly IBlobStorage _blobstorage;
        public TableStorageService(IConfiguration configuration, IBlobStorage blobstorage)
        {
            _configuration = configuration;
            _blobstorage = blobstorage;
        }
        public async Task<Attendee> GetAttendee(string Industry, string id)
        {
            var tableClient = await GetTableClient();

            return await tableClient.GetEntityAsync<Attendee>(Industry, id);
        }

        public async Task<List<Attendee>> GetAttendees()
        {
            var tableClient = await GetTableClient();
            Pageable<Attendee> attendeeEntityt = tableClient.Query<Attendee>();
            return attendeeEntityt.ToList();
        }

        public async Task Upsert(Attendee entity)
        {
            var tableClient = await GetTableClient();
            await tableClient.UpsertEntityAsync(entity);

        }

        public async Task Delete(string Industry, string id)
        {
            var tableClient = await GetTableClient();
            await tableClient.DeleteEntityAsync(Industry, id);

        }

        private async Task<TableClient> GetTableClient()
        {
            var serviceClient = new TableServiceClient(_configuration["StorageConnectionString"]);
            var tableclient = serviceClient.GetTableClient(TableName);
            await tableclient.CreateIfNotExistsAsync();
            return tableclient;

        }
    }
}
