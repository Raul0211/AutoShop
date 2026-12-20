using AutoShop.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoShop.Data
{
    /// <summary>
    /// El esquema real se administra con scripts T-SQL en Database/Migraciones.
    /// Esta configuración replica ese esquema (nombres de restricciones, defaults, CHECKs e índices)
    /// para que el modelo de EF coincida con la BD.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Auto> Auto { get; set; }
        public DbSet<TipoAuto> TipoAuto { get; set; }
        public DbSet<UnidadAuto> UnidadAuto { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Empleado> Empleado { get; set; }
        public DbSet<Aseguradora> Aseguradora { get; set; }
        public DbSet<Seguro> Seguro { get; set; }
        public DbSet<Autoparte> Autoparte { get; set; }
        public DbSet<CotizacionAuto> CotizacionAuto { get; set; }
        public DbSet<DetalleCotizacion> DetalleCotizacion { get; set; }
        public DbSet<VentaAuto> VentaAuto { get; set; }
        public DbSet<PedidoAutoparte> PedidoAutoparte { get; set; }
        public DbSet<DetallePedidoAutoparte> DetallePedidoAutoparte { get; set; }
        public DbSet<VentaSeguro> VentaSeguro { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Configuración de las tablas de Identity
            base.OnModelCreating(builder);

            builder.Entity<Auto>(e =>
            {
                e.Property(a => a.Stock).HasDefaultValue(0);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Auto_PrecioBase", "PrecioBase >= 0");
                    t.HasCheckConstraint("CK_Auto_Stock", "Stock >= 0");
                    t.HasCheckConstraint("CK_Auto_Anio", "Anio >= 1990 AND Anio <= YEAR(GETDATE()) + 1");
                });
            });

            builder.Entity<TipoAuto>(e =>
            {
                e.HasIndex(t => t.Nombre).IsUnique().HasDatabaseName("UQ_TipoAuto_Nombre");
                // Mismos Id que insertó 001_mejoras_esquema.sql
                e.HasData(
                    new TipoAuto { IdTipoAuto = 1, Nombre = "Sedán" },
                    new TipoAuto { IdTipoAuto = 2, Nombre = "Hatchback" },
                    new TipoAuto { IdTipoAuto = 3, Nombre = "SUV" },
                    new TipoAuto { IdTipoAuto = 4, Nombre = "Pickup" },
                    new TipoAuto { IdTipoAuto = 5, Nombre = "Van" });
            });

            builder.Entity<UnidadAuto>(e =>
            {
                e.HasIndex(u => u.VIN).IsUnique().HasDatabaseName("UQ_UnidadAuto_VIN");
                e.Property(u => u.Estatus).HasDefaultValue(Models.UnidadAuto.EstatusDisponible);
                e.Property(u => u.FechaIngreso).HasDefaultValueSql("GETDATE()");
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_UnidadAuto_VIN", "LEN(VIN) = 17");
                    t.HasCheckConstraint("CK_UnidadAuto_Estatus", "Estatus IN ('Disponible', 'Apartado', 'Vendido')");
                });
            });

            builder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Cliente_Email")
                .HasFilter("[Email] IS NOT NULL");

            builder.Entity<Empleado>(e =>
            {
                e.HasIndex(x => x.Email)
                    .IsUnique()
                    .HasDatabaseName("UQ_Empleado_Email")
                    .HasFilter("[Email] IS NOT NULL");
                // ValueGeneratedNever: EF siempre envía el valor; si no, un Activo = false
                // se omitiría en el INSERT y la BD pondría su DEFAULT 1.
                e.Property(x => x.Activo).HasDefaultValue(true).ValueGeneratedNever();
            });

            builder.Entity<Autoparte>(e =>
            {
                e.Property(a => a.Stock).HasDefaultValue(0);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Autoparte_Precio", "Precio >= 0");
                    t.HasCheckConstraint("CK_Autoparte_Stock", "Stock >= 0");
                });
            });

            builder.Entity<Seguro>()
                .ToTable(t => t.HasCheckConstraint("CK_Seguro_Precio", "Precio >= 0"));

            builder.Entity<CotizacionAuto>(e =>
            {
                e.Property(c => c.Fecha).HasDefaultValueSql("GETDATE()");
                e.Property(c => c.Estatus).HasDefaultValue(Models.CotizacionAuto.EstatusPendiente);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_CotizacionAuto_PrecioFinal", "PrecioFinal >= 0");
                    t.HasCheckConstraint("CK_CotizacionAuto_Estatus", "Estatus IN ('Pendiente', 'Aceptada', 'Rechazada', 'Vencida')");
                });
            });

            builder.Entity<DetalleCotizacion>()
                .ToTable(t => t.HasCheckConstraint("CK_DetalleCotizacion_Monto", "Monto >= 0"));

            builder.Entity<VentaAuto>(e =>
            {
                e.Property(v => v.Fecha).HasDefaultValueSql("GETDATE()");
                // Uno a uno: una unidad se vende como máximo una vez (UQ_VentaAuto_IdUnidadAuto)
                e.HasOne(v => v.UnidadAuto)
                    .WithOne(u => u.VentaAuto)
                    .HasForeignKey<VentaAuto>(v => v.IdUnidadAuto);
                e.HasIndex(v => v.IdUnidadAuto).IsUnique().HasDatabaseName("UQ_VentaAuto_IdUnidadAuto");
                e.ToTable(t => t.HasCheckConstraint("CK_VentaAuto_PrecioFinal", "PrecioFinal >= 0"));
            });

            builder.Entity<PedidoAutoparte>(e =>
            {
                e.Property(p => p.Fecha).HasDefaultValueSql("GETDATE()");
                e.ToTable(t => t.HasCheckConstraint("CK_PedidoAutoparte_Total", "Total >= 0"));
            });

            builder.Entity<DetallePedidoAutoparte>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_DetallePedidoAutoparte_Cantidad", "Cantidad > 0");
                    t.HasCheckConstraint("CK_DetallePedidoAutoparte_PrecioUnitario", "PrecioUnitario >= 0");
                });

            builder.Entity<VentaSeguro>(e =>
            {
                e.Property(v => v.Fecha).HasDefaultValueSql("GETDATE()");
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_VentaSeguro_Fechas", "FechaFin > FechaInicio");
                    t.HasCheckConstraint("CK_VentaSeguro_PrecioPagado", "PrecioPagado >= 0");
                });
            });

            // En la BD todas las FK de las tablas del negocio son NO ACTION (EF por defecto usaría CASCADE).
            // Se filtra por namespace para no alterar las relaciones de Identity.
            var fksNegocio = builder.Model.GetEntityTypes()
                .Where(e => e.ClrType.Namespace == typeof(Auto).Namespace)
                .SelectMany(e => e.GetForeignKeys());

            foreach (var fk in fksNegocio)
            {
                fk.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }
    }
}
