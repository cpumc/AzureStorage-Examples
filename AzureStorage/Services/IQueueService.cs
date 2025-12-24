using AzureStorage.Models;

namespace AzureStorage.Services
{
    public interface IQueueService
    {
        void SendMessage(EmailMessage emailMessage);
    }
}