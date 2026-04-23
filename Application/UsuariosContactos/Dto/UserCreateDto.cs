using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.UsuariosContactos.Dto
{
    public class UserCreateDto
    {
        [Required]
        public int PersonaId { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        public bool Activo { get; set; } = true;
    }
}
