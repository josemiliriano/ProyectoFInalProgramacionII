using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Phone.Dto
{
    public class PhoneDto
    {
        public int PersonId { get; set; }
        public string Number { get; set; } = null!;
        public string Type { get; set; } = null!;
    }
}
