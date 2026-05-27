using System.ComponentModel.DataAnnotations;

namespace CRUD2.Models
{
    public class Student
    {

        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal Studentfees { get; set; }
    }

}

