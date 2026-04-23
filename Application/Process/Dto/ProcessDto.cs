using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Application.Process.Dto
{
    public class ProcessDto
    {
        [Required]
        public int UserId { get; set; }
        public int? PersonId { get; set; }

        [Required]
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        [Required]
        public DateTime ExpirationDate { get; set; }
        public bool IsComplete { get; set; }

    }
}
