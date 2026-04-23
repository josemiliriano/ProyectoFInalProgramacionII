using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Email.Dto
{
    public class EmailDto
    {
        public int PersonId { get; set; }
        public string email { get; set; } = null!;
    }
}
