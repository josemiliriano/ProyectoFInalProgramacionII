using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class Tarea
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? PersonId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        [Column(TypeName = "date")]
        public DateTime ExpirationDate { get; set; }
        public bool IsComplete { get; set; } = false;
        [Column(TypeName = "date")]
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public Usuario User { get; set; }
        public Person Person { get; set; }
    }
}
