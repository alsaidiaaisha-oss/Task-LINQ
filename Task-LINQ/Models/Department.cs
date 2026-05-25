using System.Collections.Generic;

namespace Task_LINQ.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Student> students { get; set; } = new();
    }
}