using Application.Email;
using Application.Email.Dto;
using Infraestructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class EmailController : Controller
    {
        private readonly IEmailAppService _emailServices;
        private readonly MyDataContext _context;

        public EmailController(IEmailAppService emailServices, MyDataContext context)
        {
            _emailServices = emailServices;
            _context = context;
        }        
        public IActionResult Index()
        {
            var emails = _emailServices.GetAllEmail();
            return View(emails);
        }        
        public IActionResult Create()
        {
            ViewBag.Persons = _context.Persons.ToList();
            return View();
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmailDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            _emailServices.AddEmail(dto);
            return RedirectToAction(nameof(Index));
        }       
        public IActionResult Edit(int id)
        {
            var email = _emailServices.GetEmailById(id);
            if (email == null)
                return NotFound();

            var dto = new EmailDto
            {
                PersonId = email.PersonId,
                email = email.email
            };

            ViewBag.Persons = _context.Persons.ToList();

            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, EmailDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            var result = _emailServices.UpdateEmail(id, dto);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }        
        public IActionResult Delete(int id)
        {
            var email = _emailServices.GetEmailById(id);
            if (email == null)
                return NotFound();

            return View(email);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _emailServices.DeleteEmail(id);
            return RedirectToAction(nameof(Index));
        }
    }

}
