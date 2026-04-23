using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.UsuariosContactos.Dto
{
    public class UserEditDto
    {
        [Required]
        public int PersonaId { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string? Password { get; set; } 

        public bool Activo { get; set; } = true;
    }
}
