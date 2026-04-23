using Application.Persona;
using Application.Persona.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class PersonController : Controller
    {
        private readonly IPersonAppService _personService;

        public PersonController(IPersonAppService personService)
        {
            _personService = personService;
        }
        
        public IActionResult Index()
        {
            var personas = _personService.GetAllPerson();
            return View(personas);
        }

       
        public IActionResult Details(int id)
        {
            var persona = _personService.GetPersonById(id);
            if (persona == null)
                return NotFound();

            return View(persona);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PersonDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            _personService.AddPerson(dto);
            return RedirectToAction(nameof(Index));
        }

        
        public IActionResult Edit(int id)
        {
            var persona = _personService.GetPersonById(id);
            if (persona == null)
                return NotFound();

            return View(persona);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Person person)
        {
            if (!ModelState.IsValid)
                return View(person);

            var dto = new PersonDto
            {
                Name = person.Name,
                LastName = person.LastName,
                Address = person.Address,
                Birthdate = person.Birthdate
            };

            _personService.UpdatePerson(id, dto);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var persona = _personService.GetPersonById(id);
            if (persona == null)
                return NotFound();

            return View(persona);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _personService.DeletePerson(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
