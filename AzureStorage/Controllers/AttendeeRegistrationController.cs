using AzureStorage.Data;
using AzureStorage.Models;
using AzureStorage.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AzureStorage.Controllers
{
    public class AttendeeRegistrationController : Controller
    {
        private readonly ITableStorageService _tableStorage;
        private readonly IBlobStorage _blobStorage;
        private readonly IQueueService _queueService;
        public AttendeeRegistrationController(ITableStorageService tableStorageService, IBlobStorage blobStorage, IQueueService queueService)
        {
            _tableStorage = tableStorageService;
            _blobStorage = blobStorage;
            _queueService = queueService;
        }
        // GET: AttendeeRegistration
        public async Task<ActionResult> Index()
        {
            var data = await _tableStorage.GetAttendees();
            foreach (var item in data)
            {
                if (!string.IsNullOrEmpty(item.ImageName))
                    item.ImageName = _blobStorage.GetBlobImageName(item.ImageName);
            }
            return View(data);
        }

        // GET: AttendeeRegistration/Details/5
        public async Task<ActionResult> Details(string id, string Industry)
        {
            var data = await _tableStorage.GetAttendee(Industry, id);
            return View(data);
        }

        // GET: AttendeeRegistration/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AttendeeRegistration/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Attendee attendee, IFormFile formfile)
        {
            try
            {
                attendee.PartitionKey = attendee.Industry;
                attendee.RowKey = Guid.NewGuid().ToString();
                if (formfile?.Length > 0)
                {
                    attendee.ImageName = _blobStorage.UploadBlob(formfile, attendee.RowKey);
                }
                else
                {
                    attendee.ImageName = "default.jpg";
                }

                await _tableStorage.Upsert(attendee);

                var email = new EmailMessage()
                {
                    EmailAddress =attendee.EmailAddress,
                    Name = "Name of the person",
                    messagebody = "Message body",
                    Subject = "Test"

                };
                _queueService.SendMessage(email);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AttendeeRegistration/Edit/5
        public async Task<ActionResult> Edit(string id, string industry)
        {
            var data = await _tableStorage.GetAttendee(industry, id);
            return View(data);
        }

        // POST: AttendeeRegistration/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Attendee attendee)
        {
            try
            {
                attendee.PartitionKey = attendee.Industry;
                await _tableStorage.Upsert(attendee);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AttendeeRegistration/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AttendeeRegistration/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
