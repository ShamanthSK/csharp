using Microsoft.EntityFrameworkCore;

public class EmployeeADOContext(DbContextOptions<EmployeeADOContext> options) : DbContext(options)
{
    public DbSet<EmployeeADO.Models.Employee> Employee { get; set; } = default!;
}
