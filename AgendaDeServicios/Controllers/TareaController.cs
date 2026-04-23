using Application.Process;
using Application.Process.Dto;
using Infraestructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class TareaController : Controller
    {
        private readonly IProcessAppService _tareaService;
        private readonly MyDataContext _context;

        public TareaController(IProcessAppService tareaService, MyDataContext context)
        {
            _tareaService = tareaService;
            _context = context;
        }        
        public IActionResult Index()
        {
            var tareas = _tareaService.GetAllProcess();
            return View(tareas);
        }       
        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            ViewBag.Persons = _context.Persons.ToList();
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProcessDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = _context.Users.ToList();
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            _tareaService.AddProcess(dto);
            return RedirectToAction(nameof(Index));
        }        
        public IActionResult Edit(int id)
        {
            var tarea = _tareaService.GetProcessById(id);

            if (tarea == null)
                return NotFound();

            var dto = new ProcessDto
            {
                UserId = tarea.UserId,
                PersonId = tarea.PersonId,
                Title = tarea.Title,
                Description = tarea.Description,
                ExpirationDate = tarea.ExpirationDate,
                IsComplete = tarea.IsComplete
            };

            ViewBag.Users = _context.Users.ToList();
            ViewBag.Persons = _context.Persons.ToList();

            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProcessDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = _context.Users.ToList();
                ViewBag.Persons = _context.Persons.ToList();
                return View(dto);
            }

            var result = _tareaService.UpdateProcess(id, dto);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }        
        public IActionResult Delete(int id)
        {
            var tarea = _tareaService.GetProcessById(id);

            if (tarea == null)
                return NotFound();

            return View(tarea);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _tareaService.DeleteProcess(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
