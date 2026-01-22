using Microsoft.EntityFrameworkCore;
using APIEmpleados.Models;

namespace APIEmpleados.Data;

public class EmpleadosContext : DbContext
{
    public EmpleadosContext(DbContextOptions<EmpleadosContext> options)
        : base(options)
    {
    }

    public DbSet<Empleado> Empleados { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Cargo).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Salario).HasColumnType("decimal(18,2)");
        });
    }
}
