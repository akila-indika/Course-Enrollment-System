using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace StudentManagement.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(0, 10)]
        public int Credits { get; set; } = 0;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
