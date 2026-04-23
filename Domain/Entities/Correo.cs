using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Correo
    {
        [Key]
        public int Id { get; set; }
        public int PersonId { get; set; }
        public string email { get; set; } = null!;
        public Person Person { get; set; } = null!;
    }
}
