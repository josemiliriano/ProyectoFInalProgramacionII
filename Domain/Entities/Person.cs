using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Text;

namespace Domain.Entities
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        [Column(TypeName = "date")]
        public DateTime? Birthdate { get; set; }
        [Column(TypeName = "date")]
        public DateTime CreationTime { get; set; } = DateTime.Now;

        public Usuario? User { get; set; }
        public ICollection<Contacto> ContactWhitPerson { get; set; } = new List<Contacto>();
        public ICollection<Telefono> Phone { get; set; } = new List<Telefono>();
        public ICollection<Correo> Email { get; set; } = new List<Correo>();
        public ICollection<Tarea> Task { get; set; } = new List<Tarea>();

    }
}
