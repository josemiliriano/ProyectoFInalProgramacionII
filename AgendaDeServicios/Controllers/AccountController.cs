using Application.UsuariosContactos;
using Application.UsuariosContactos.Dto;
using Microsoft.AspNetCore.Mvc;

namespace AgendaDeServicios.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserAppServices _usuarioService;

        public AccountController(IUserAppServices usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET
        public IActionResult Login()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = _usuarioService.ValidateUser(dto.Email, dto.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas");
                return View(dto);
            }

            // 🔥 Aquí creamos sesión simple
            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
