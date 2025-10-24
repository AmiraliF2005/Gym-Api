using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Class
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public List<Member> Members { get; set; } = new();
    }
}
