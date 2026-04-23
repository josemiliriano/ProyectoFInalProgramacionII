using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Domain.Entities
{
    public class Telefono
    {
        [Key]
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;

    }
}
