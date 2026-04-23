using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        public int PersonaId { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool Activo { get; set; } = true;

        
        public Person Person { get; set; } = null!;
        public ICollection<Tarea> Task { get; set; } = new List<Tarea>();
    }
}
