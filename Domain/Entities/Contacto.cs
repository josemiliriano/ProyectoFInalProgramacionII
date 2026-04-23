using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }
        public int PersonaId { get; set; }   
        public int UsuarioId { get; set; }   
        public string? Empresa { get; set; }
        public string? Notas { get; set; }

       
        public Person Person { get; set; } = null!;
        public Usuario User { get; set; } = null!;
    }
}
