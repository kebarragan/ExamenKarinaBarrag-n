using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Viajes.Models;

namespace Viajes.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Destinos> Destinos { get; set; }

        public virtual DbSet<Reservas> Reservas { get; set; }

        public virtual DbSet<Turistas> Turistas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Destinos>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Destinos__3213E83F0188C1D6");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Costo)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("costo");
                entity.Property(e => e.Descripcion)
                    .HasMaxLength(500)
                    .HasColumnName("descripcion");
                entity.Property(e => e.Nombre)
                    .HasMaxLength(150)
                    .HasColumnName("nombre");
                entity.Property(e => e.Pais)
                    .HasMaxLength(100)
                    .HasColumnName("pais");
            });

            modelBuilder.Entity<Reservas>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Reservas__3213E83F99F8271B");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CantidadPersonas).HasColumnName("cantidad_personas");
                entity.Property(e => e.DestinoId).HasColumnName("destino_id");
                entity.Property(e => e.FechaReserva)
                    .HasDefaultValueSql("(sysdatetime())")
                    .HasColumnName("fecha_reserva");
                entity.Property(e => e.FechaViaje).HasColumnName("fecha_viaje");
                entity.Property(e => e.Total)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("total");
                entity.Property(e => e.TuristaId).HasColumnName("turista_id");

                entity.HasOne(d => d.Destino).WithMany(p => p.Reservas)
                    .HasForeignKey(d => d.DestinoId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Reservas_Destinos");

                entity.HasOne(d => d.Turista).WithMany(p => p.Reservas)
                    .HasForeignKey(d => d.TuristaId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Reservas_Turistas");
            });

            modelBuilder.Entity<Turistas>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Turistas__3213E83F45F78BD2");

                entity.HasIndex(e => e.Email, "UQ__Turistas__AB6E6164BC5F2E01").IsUnique();

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Apellido)
                    .HasMaxLength(100)
                    .HasColumnName("apellido");
                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .HasColumnName("email");
                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .HasColumnName("nombre");
                entity.Property(e => e.Telefono)
                    .HasMaxLength(30)
                    .HasColumnName("telefono");
            });

        }
    }
}
