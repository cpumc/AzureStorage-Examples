using Azure.Storage.Queues;
using AzureStorage.Models;
using Newtonsoft.Json;

namespace AzureStorage.Services
{
    public class QueueService : IQueueService
    {
        private readonly IConfiguration _configuration;
        private const string QueueName = "queue-name";
        public QueueService(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        public void SendMessage(EmailMessage emailMessage)
        {
            var query = new QueueClient(_configuration["StorageConnectionString"], QueueName,
                new QueueClientOptions
                {
                    MessageEncoding = QueueMessageEncoding.Base64
                }
                );


            query.CreateIfNotExists();
            var message = JsonConvert.SerializeObject(emailMessage);
            query.SendMessage(message);
        }
    }
}
