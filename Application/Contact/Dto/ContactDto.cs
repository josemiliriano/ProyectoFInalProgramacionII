using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contact.Dto
{
    public class ContactDto
    {
        public int PersonaId { get; set; }
        public int UsuarioId { get; set; }
        public string? Empresa { get; set; }
        public string? Notas { get; set; }
    }
}
