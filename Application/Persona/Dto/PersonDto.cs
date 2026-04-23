using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Persona.Dto
{
    public class PersonDto
    {
        public string Name { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public DateTime? Birthdate { get; set; }        
    }
}
