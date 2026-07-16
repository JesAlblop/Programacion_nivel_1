using Microsoft.EntityFrameworkCore;

namespace Programacion_nivel_1.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Libro> Libros { get; set; }
}