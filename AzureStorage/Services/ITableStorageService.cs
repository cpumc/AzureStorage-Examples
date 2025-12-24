using AzureStorage.Data;

namespace AzureStorage.Services
{
    public interface ITableStorageService
    {
        Task<Attendee?> GetAttendee(string industry, string id);
        Task<List<Attendee>> GetAttendees();
        Task Upsert(Attendee entity);
        Task Delete(string industry, string id);
    }
}
