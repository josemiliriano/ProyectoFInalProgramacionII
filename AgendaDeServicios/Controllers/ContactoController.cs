using Application.Contact;
using Application.Contact.Dto;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class ContactoController : Controller
    {
        private readonly IContactAppService _contactService;
        public ContactoController(IContactAppService contactService)
        {
            _contactService = contactService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult listarContacto()
        {
            var listPersona = _contactService.GetAllContact();
            return Ok(listPersona);
        }
        public IActionResult ConsultarContacto(int id)
        {
            var Contacto = _contactService.GetContactById(id);
            return Ok(Contacto);
        }
        public IActionResult CrearContacto(ContactDto dto)
        {
            var contacto = _contactService.AddContact(dto);
            return Ok(contacto);
        }
        public IActionResult ActualizarContacto(int id, ContactDto dto)
        {
            var contacto = _contactService.UpdateContact(id, dto);
            if (contacto == null)
            {
                return NotFound();
            }
            return Ok(contacto);
        }
        public IActionResult BorrarContacto(int id)
        {
            var contacto = _contactService.GetContactById(id);
            if (contacto == null)
            {
                return NotFound();
            }
            return Ok(contacto);
        }

    }


}
