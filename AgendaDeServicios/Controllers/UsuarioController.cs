using Application.UsuariosContactos;
using Application.UsuariosContactos.Dto;
using Infraestructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{   
        public class UsuarioController : Controller
        {
            private readonly IUserAppServices _userService;
            private readonly MyDataContext _context;

            public UsuarioController(IUserAppServices userService, MyDataContext context)
            {
                _userService = userService;
                _context = context;
            }

            // LISTA
            public IActionResult Index()
            {
                return View(_userService.GetAllUser());
            }

            // DETAILS
            public IActionResult Details(int id)
            {
                var user = _userService.GetUserById(id);
                if (user == null) return NotFound();

                return View(user);
            }

            // CREATE GET
            public IActionResult Create()
            {
                ViewBag.Persons = _context.Persons
                    .Where(p => p.User == null)
                    .Select(p => new
                    {
                        p.Id,
                        FullName = p.Name + " " + p.LastName
                    }).ToList();

                return View();
            }

            // CREATE POST
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(UserCreateDto dto)
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Persons = _context.Persons
                        .Where(p => p.User == null)
                        .Select(p => new
                        {
                            p.Id,
                            FullName = p.Name + " " + p.LastName
                        }).ToList();

                    return View(dto);
                }

                _userService.AddUser(dto);
                return RedirectToAction(nameof(Index));
            }

            // EDIT GET
            public IActionResult Edit(int id)
            {
                var user = _userService.GetUserById(id);
                if (user == null) return NotFound();

                var dto = new UserEditDto
                {
                    PersonaId = user.PersonaId,
                    Email = user.Email,
                    Activo = user.Activo
                };

                ViewBag.Persons = _context.Persons.ToList();

                return View(dto);
            }

            // EDIT POST
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(int id, UserEditDto dto)
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Persons = _context.Persons.ToList();
                    return View(dto);
                }

                var result = _userService.UpdateUser(id, dto);
                if (!result) return NotFound();

                return RedirectToAction(nameof(Index));
            }
            
            public IActionResult Delete(int id)
            {
                var user = _userService.GetUserById(id);
                if (user == null) return NotFound();

                return View(user);
            }

            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                _userService.DeleteUser(id);
                return RedirectToAction(nameof(Index));
            }
        }
    }

