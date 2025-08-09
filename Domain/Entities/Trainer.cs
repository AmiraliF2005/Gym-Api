using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Trainer
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Specialization { get; set; }
        public required string Phone { get; set; }
        public string? Schedule { get; set; }

        public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    }
}
