using Microsoft.EntityFrameworkCore;

public class Employee_EntityContext(DbContextOptions<Employee_EntityContext> options) : DbContext(options)
{
    public DbSet<Employee_Entity.Models.Employee> Employee { get; set; } = default!;
}
