using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ClassRegisteration
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ClassId { get; set; }
        public DateTime RegisterationDate { get; set; }
        public  User? User { get; set; } 
        public Class? Class { get; set; }
        public decimal Price { get; set; }
    }
}
