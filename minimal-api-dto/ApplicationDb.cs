using Microsoft.EntityFrameworkCore;
using minimal_api_dto;

namespace minimal_api_dto;
public class ApplicationDb : DbContext
{
    public ApplicationDb(DbContextOptions<ApplicationDb> options) : base(options)
    {
    }
    public DbSet<Person> People { get; set; }
    public DbSet<Education> Educations { get; set; }
}