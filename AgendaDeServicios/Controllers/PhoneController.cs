using Application.Phone;
using Application.Phone.Dto;
using Infraestructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class PhoneController : Controller
    {
        private readonly IPhoneAppService _phoneService;
        private readonly MyDataContext _context;

        public PhoneController(IPhoneAppService phoneService, MyDataContext context)
        {
            _phoneService = phoneService;
            _context = context;
        }        
        public IActionResult Index()
        {
            var phones = _phoneService.GetAllPhone();
            return View(phones);
        }        
        public IActionResult Create()
        {
            ViewBag.Persons = _context.Persons.ToList();
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PhoneDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            _phoneService.AddPhone(dto);
            return RedirectToAction(nameof(Index));
        }        
        public IActionResult Edit(int id)
        {
            var phone = _phoneService.GetPhoneById(id);

            if (phone == null)
                return NotFound();

            var dto = new PhoneDto
            {
                PersonId = phone.PersonId,
                Number = phone.Number,
                Type = phone.Type
            };

            ViewBag.Persons = _context.Persons.ToList();

            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PhoneDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            var result = _phoneService.UpdatePhone(id, dto);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }        
        public IActionResult Delete(int id)
        {
            var phone = _phoneService.GetPhoneById(id);

            if (phone == null)
                return NotFound();

            return View(phone);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _phoneService.DeletePhone(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
