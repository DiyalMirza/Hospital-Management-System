using cloudscribe.Pagination.Models;
using Hospital.Models;
using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("admin")]
    public class HospitalsController : Controller
    {
       
        private IHospitalInfo _hospitalInfo;

        public HospitalsController(IHospitalInfo hospitalinfo)
        {
            _hospitalInfo = hospitalinfo;
        }

        public IActionResult Index(int pageNumber=1, int pageSize=10)
        {
            return View(_hospitalInfo.GetAll(pageNumber,pageSize));
        }

        public IActionResult Delete(int id)
        {
            _hospitalInfo.DeleteHospitalInfo(id); 
            return RedirectToAction("Index");
        }







        // GET: /HospitalInfo/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _hospitalInfo.GetHospitalById(id); // Get data from service
            return View(viewModel); // Return Edit.cshtml with data
        }

        // POST: /HospitalInfo/Edit
        [HttpPost]
        public IActionResult Edit(HospitalInfoViewModel vm)
        {
            _hospitalInfo.UpdateHospitalInfo(vm); // Update using service
            return RedirectToAction("Index"); // Go back to list page
        }




        // GET: /HospitalInfo/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(); // Return empty form for Create
        }

        // POST: /HospitalInfo/Create
        [HttpPost]
        public IActionResult Create(HospitalInfoViewModel vm)
        {
            _hospitalInfo.InsertHospitalInfo(vm); // Save new hospital
            return RedirectToAction("Index");
        }




        

    }
}
