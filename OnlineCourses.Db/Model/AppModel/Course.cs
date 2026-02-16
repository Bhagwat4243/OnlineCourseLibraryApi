using OnlineCourses.Db.Model.AuthModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Db.Model.AppModel
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int DurationInHours { get; set; }
        public string InstructorId { get; set; }
        public ApplicationUser Instructor { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdateOn { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Enrollment> Enrollments { get; set; }
    }
}
