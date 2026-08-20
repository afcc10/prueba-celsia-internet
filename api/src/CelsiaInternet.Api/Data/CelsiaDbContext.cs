using CelsiaInternet.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CelsiaInternet.Api.Data;

public class CelsiaDbContext : DbContext
{
    public CelsiaDbContext(DbContextOptions<CelsiaDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servicio> Servicios => Set<Servicio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("clientes");
            entity.HasKey(c => c.Identificacion);

            entity.Property(c => c.Identificacion).HasColumnName("identificacion").HasMaxLength(20);
            entity.Property(c => c.Nombres).HasColumnName("nombres").HasMaxLength(80).IsRequired();
            entity.Property(c => c.Apellidos).HasColumnName("apellidos").HasMaxLength(80).IsRequired();
            entity.Property(c => c.TipoIdentificacion).HasColumnName("tipoIdentificacion").HasMaxLength(2).IsRequired();
            entity.Property(c => c.FechaNacimiento).HasColumnName("fechaNacimiento").HasColumnType("date").IsRequired();
            entity.Property(c => c.NumeroCelular).HasColumnName("numeroCelular").HasMaxLength(20).IsRequired();
            entity.Property(c => c.CorreoElectronico).HasColumnName("correoElectronico").HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.ToTable("servicios");
            entity.HasKey(s => new { s.Identificacion, s.NombreServicio });

            entity.Property(s => s.Identificacion).HasColumnName("identificacion").HasMaxLength(20);
            entity.Property(s => s.NombreServicio).HasColumnName("servicio").HasMaxLength(80);
            entity.Property(s => s.FechaInicio).HasColumnName("fechaInicio").HasColumnType("date").IsRequired();
            entity.Property(s => s.UltimaFacturacion).HasColumnName("ultimaFacturacion").HasColumnType("date").IsRequired();
            entity.Property(s => s.UltimoPago).HasColumnName("ultimoPago").IsRequired().HasDefaultValue(0);

            entity.HasOne(s => s.Cliente)
                .WithMany(c => c.Servicios)
                .HasForeignKey(s => s.Identificacion)
                .HasConstraintName("servicios_FK1")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
