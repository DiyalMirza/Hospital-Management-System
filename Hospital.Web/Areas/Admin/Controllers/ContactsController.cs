using cloudscribe.Pagination.Models;
using Hospital.Models;
using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("admin")]
    public class ContactsController : Controller
    {
       
        private IContactService _contact;
        private IHospitalInfo _hospitalInfo;

        public ContactsController(IContactService contact, IHospitalInfo hospitalInfo)
        {
            _contact = contact;
            _hospitalInfo = hospitalInfo;
        }

        public IActionResult Index(int pageNumber=1, int pageSize=10)
        {
            var Contacts = _contact.GetAll(pageNumber, pageSize);

            // Log the number of Contacts to check if data is returned
            System.Diagnostics.Debug.WriteLine($"Number of Contacts returned: {Contacts.Data.Count}");

            return View(Contacts);

        }

        public IActionResult Delete(int id)
        {
            _contact.DeleteContact(id); 
            return RedirectToAction("Index");
        }







        // GET: /Contact/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Clear the session flag to allow new submission
            //HttpContext.Session.Remove("FormSubmitted");
            HttpContext.Session.SetString("FormSubmitted", "0");

            //ViewBag.hospital = new SelectList(_hospitalInfo.GetAll(), "Id", "Name");
            var viewModel = _contact.GetContactById(id); // Get data from service
            return View(viewModel); // Return Edit.cshtml with data
        }

        // POST: /Contact/Edit
        [HttpPost]
        public IActionResult Edit(ContactViewModel vm)
        {
            // Check if the form has already been submitted
            if (HttpContext.Session.GetString("FormSubmitted") == "1")
            {
                // Prevent further submissions and redirect to a message page
                return RedirectToAction("AlreadySubmitted");
            }

            _contact.UpdateContact(vm); // Update using service
            HttpContext.Session.SetString("FormSubmitted", "1"); // ✅ Set flag
            Task.Delay(200).Wait();
            return RedirectToAction("Index"); // Go back to list page
        }




        // GET: /Contact/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Clear the session flag to allow new submission
            //HttpContext.Session.Remove("FormSubmitted");
            HttpContext.Session.SetString("FormSubmitted", "0");

            return View(); // Return empty form for Create
        }

        // POST: /Contact/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ContactViewModel vm)
        {
            // Check if the form has already been submitted
            if (HttpContext.Session.GetString("FormSubmitted") == "1")
            {
                // Prevent further submissions and redirect to a message page
                return RedirectToAction("AlreadySubmitted");
            }

            _contact.InsertContact(vm); // Save new Contact
            HttpContext.Session.SetString("FormSubmitted", "1"); // ✅ Set flag
            Task.Delay(200).Wait();
            return RedirectToAction("Index");
        }






        // Action to show the 'Already Submitted' message
        public IActionResult AlreadySubmitted()
        {
            // This view will display a message informing the user that the form has already been submitted
            return View();
        }
    }
}
