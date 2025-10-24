using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Dtos
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    }
}
