using EduHub.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Tự động nạp toàn bộ cấu hình Fluent API trong assembly hiện tại
        mb.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
