using Microsoft.EntityFrameworkCore;
using Task_LINQ.Data;

AppDbContext context = new();

Console.WriteLine("=================================");
Console.WriteLine("Department Name | Students Count");
Console.WriteLine("=================================");

var departments = context.Departments
                         .Include(d => d.students)
                         .ToList();

foreach (var dept in departments)
{
    Console.WriteLine($"{dept.Name,-15} | {dept.students.Count}");
}