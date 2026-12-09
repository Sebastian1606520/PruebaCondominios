using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Models;

namespace PruebaCondominios.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ==========================================
        // TABLAS PRINCIPALES Y ESTRUCTURA
        // ==========================================
        public DbSet<Condominio> Condominios { get; set; }
        public DbSet<Bloque> Bloques { get; set; }
        public DbSet<Domicilios> Domicilios { get; set; }
        public DbSet<TipoDomicilio> TiposDomicilio { get; set; }
        public DbSet<TipoHabitante> TiposHabitante { get; set; }
        public DbSet<Habitante> Habitantes { get; set; }
        public DbSet<DomicilioHabitantes> DomicilioHabitantes { get; set; }

        // ==========================================
        // ÁREAS COMUNES
        // ==========================================
        public DbSet<TipoAreaComun> TiposAreaComun { get; set; }
        public DbSet<AreaComun> AreasComunes { get; set; }
        public DbSet<ArriendoAreaComun> ArriendosAreaComun { get; set; }

        // ==========================================
        // FINANZAS Y PAGOS
        // ==========================================
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<CuentaBancaria> CuentasBancarias { get; set; }
        public DbSet<ValorCuota> ValoresCuota { get; set; }
        public DbSet<Cuota> Cuotas { get; set; }
        public DbSet<PagoCuota> PagosCuotas { get; set; }
        public DbSet<FormaPago> FormasPago { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<DetalleMovimiento> DetalleMovimientos { get; set; }
        public DbSet<TipoMovimiento> TiposMovimiento { get; set; }
        public DbSet<ComprobantePago> ComprobantesPago { get; set; }

        // ==========================================
        // SEGURIDAD Y PERMISOS
        // ==========================================
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<UsuarioRol> UsuariosRoles { get; set; }
        public DbSet<RolPermiso> RolesPermisos { get; set; }
        public DbSet<UsuarioCondominio> UsuariosCondominios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // RELACIONES: ESTRUCTURA CONDOMINIAL
            // ==========================================

            // Condominio 1 : N Bloques
            modelBuilder.Entity<Bloque>()
                .HasOne(b => b.Condominio)
                .WithMany(c => c.Bloques)
                .HasForeignKey(b => b.IdCondominio)
                .OnDelete(DeleteBehavior.Restrict);

            // Bloque 1 : N Domicilios
            modelBuilder.Entity<Domicilios>()
                .HasOne(d => d.Bloque)
                .WithMany(b => b.Domicilios)
                .HasForeignKey(d => d.IdBloque)
                .OnDelete(DeleteBehavior.Restrict);

            // Tipo Domicilio 1 : N Domicilios
            modelBuilder.Entity<Domicilios>()
                .HasOne(d => d.TipoDomicilio)
                .WithMany(t => t.Domicilios)
                .HasForeignKey(d => d.IdTipoDomicilio)
                .OnDelete(DeleteBehavior.Restrict);

            // Tipo Habitante 1 : N Habitantes
            modelBuilder.Entity<Habitante>()
                .HasOne(h => h.TipoHabitante)
                .WithMany(t => t.Habitantes)
                .HasForeignKey(h => h.IdTipoHabitante)
                .OnDelete(DeleteBehavior.Restrict);

            // Domicilio 1 : N DomicilioHabitantes
            modelBuilder.Entity<DomicilioHabitantes>()
                .HasOne(dh => dh.Domicilio)
                .WithMany(d => d.DomicilioHabitantes)
                .HasForeignKey(dh => dh.IdDomicilio)
                .OnDelete(DeleteBehavior.Restrict);

            // Habitante 1 : N DomicilioHabitantes
            modelBuilder.Entity<DomicilioHabitantes>()
                .HasOne(dh => dh.Habitante)
                .WithMany(h => h.DomicilioHabitantes)
                .HasForeignKey(dh => dh.IdHabitante)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // RELACIONES: ÁREAS COMUNES
            // ==========================================

            // Tipo Area Comun 1 : N Areas Comunes
            modelBuilder.Entity<AreaComun>()
                .HasOne(a => a.TipoAreaComun)
                .WithMany(t => t.AreasComunes)
                .HasForeignKey(a => a.IdTipoAreaComun)
                .OnDelete(DeleteBehavior.Restrict);

            // Condominio 1 : N Areas Comunes
            modelBuilder.Entity<AreaComun>()
                .HasOne(a => a.Condominio)
                .WithMany(c => c.AreasComunes)
                .HasForeignKey(a => a.IdCondominio)
                .OnDelete(DeleteBehavior.Restrict);

            // Area Comun 1 : N Arriendos
            modelBuilder.Entity<ArriendoAreaComun>()
                .HasOne(a => a.AreaComun)
                .WithMany(ac => ac.Arriendos)
                .HasForeignKey(a => a.IdAreaComun)
                .OnDelete(DeleteBehavior.Restrict);

            // DomicilioHabitante 1 : N Arriendos
            modelBuilder.Entity<ArriendoAreaComun>()
                .HasOne(a => a.DomicilioHabitante)
                .WithMany(dh => dh.ArriendosAreasComunes)
                .HasForeignKey(a => a.IdDomicilioHabitante)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // RELACIONES: FINANZAS Y BANCOS
            // ==========================================

            // Banco 1 : N Cuentas Bancarias
            modelBuilder.Entity<CuentaBancaria>()
                .HasOne(c => c.Banco)
                .WithMany(b => b.CuentasBancarias)
                .HasForeignKey(c => c.IdBanco)
                .OnDelete(DeleteBehavior.Restrict);

            // Condominio 1 : N Cuentas Bancarias
            modelBuilder.Entity<CuentaBancaria>()
                .HasOne(c => c.Condominio)
                .WithMany(c => c.CuentasBancarias)
                .HasForeignKey(c => c.IdCondominio)
                .OnDelete(DeleteBehavior.Restrict);

            // Condominio 1 : N Valores de Cuota
            modelBuilder.Entity<ValorCuota>()
                .HasOne(v => v.Condominio)
                .WithMany(c => c.ValoresCuota)
                .HasForeignKey(v => v.IdCondominio)
                .OnDelete(DeleteBehavior.Restrict);

            // Domicilio 1 : N Cuotas
            modelBuilder.Entity<Cuota>()
                .HasOne(c => c.Domicilio)
                .WithMany(d => d.Cuotas)
                .HasForeignKey(c => c.IdDomicilio)
                .OnDelete(DeleteBehavior.Restrict);

            // Valor Cuota 1 : N Cuotas
            modelBuilder.Entity<Cuota>()
                .HasOne(c => c.ValorCuota)
                .WithMany(v => v.Cuotas)
                .HasForeignKey(c => c.IdValorCuota)
                .OnDelete(DeleteBehavior.Restrict);

            // Cuota 1 : N Pagos
            modelBuilder.Entity<PagoCuota>()
                .HasOne(p => p.Cuota)
                .WithMany(c => c.Pagos)
                .HasForeignKey(p => p.IdCuota)
                .OnDelete(DeleteBehavior.Restrict);

            // Cuenta Bancaria 1 : N Pagos
            modelBuilder.Entity<PagoCuota>()
                .HasOne(p => p.CuentaBancaria)
                .WithMany(c => c.PagosCuotas)
                .HasForeignKey(p => p.IdCuentaBancaria)
                .OnDelete(DeleteBehavior.Restrict);

            // Forma de Pago 1 : N Pagos
            modelBuilder.Entity<PagoCuota>()
                .HasOne(p => p.FormaPago)
                .WithMany(f => f.PagosCuotas)
                .HasForeignKey(p => p.IdFormaPago)
                .OnDelete(DeleteBehavior.Restrict);

            // Tipo Movimiento 1 : N Movimientos
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.TipoMovimiento)
                .WithMany(t => t.Movimientos)
                .HasForeignKey(m => m.IdTipoMovimiento)
                .OnDelete(DeleteBehavior.Restrict);

            // Cuenta Bancaria 1 : N Movimientos
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.CuentaBancaria)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(m => m.IdCuentaBancaria)
                .OnDelete(DeleteBehavior.Restrict);

            // Movimiento 1 : N Detalles de Movimiento
            modelBuilder.Entity<DetalleMovimiento>()
                .HasOne(d => d.Movimiento)
                .WithMany(m => m.DetallesMovimiento)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.Restrict);

            // Pago Cuota 1 : 1 Movimiento (Opcional)
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.PagoCuota)
                .WithOne()
                .HasForeignKey<Movimiento>(m => m.IdPagoCuota)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => m.IdPagoCuota)
                .IsUnique()
                .HasFilter("[IdPagoCuota] IS NOT NULL");

            // Pago Cuota 1 : 1 Comprobante de Pago
            modelBuilder.Entity<ComprobantePago>()
                .HasOne(c => c.PagoCuota)
                .WithOne(p => p.ComprobantePago)
                .HasForeignKey<ComprobantePago>(c => c.IdPagoCuota)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // RELACIONES: SEGURIDAD Y PERMISOS
            // ==========================================

            // UsuarioRol (Clave compuesta N:M)
            modelBuilder.Entity<UsuarioRol>()
                .HasKey(ur => new { ur.IdUsuario, ur.IdRol });

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Usuario)
                .WithMany(u => u.UsuariosRoles)
                .HasForeignKey(ur => ur.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Rol)
                .WithMany(r => r.UsuariosRoles)
                .HasForeignKey(ur => ur.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            // RolPermiso (Clave compuesta N:M)
            modelBuilder.Entity<RolPermiso>()
                .HasKey(rp => new { rp.IdRol, rp.IdPermiso });

            modelBuilder.Entity<RolPermiso>()
                .HasOne(rp => rp.Rol)
                .WithMany(r => r.RolesPermisos)
                .HasForeignKey(rp => rp.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolPermiso>()
                .HasOne(rp => rp.Permiso)
                .WithMany(p => p.RolesPermisos)
                .HasForeignKey(rp => rp.IdPermiso)
                .OnDelete(DeleteBehavior.Restrict);

            // Permiso Padre : N Permisos Hijos (Autorreferencial)
            modelBuilder.Entity<Permiso>()
                .HasOne(p => p.PermisoPadre)
                .WithMany(p => p.PermisosHijos)
                .HasForeignKey(p => p.IdPermisoPadre)
                .OnDelete(DeleteBehavior.Restrict);

            // UsuarioCondominio (Clave compuesta N:M)
            modelBuilder.Entity<UsuarioCondominio>()
                .HasKey(uc => new { uc.IdUsuario, uc.IdCondominio });

            modelBuilder.Entity<UsuarioCondominio>()
                .HasOne(uc => uc.Usuario)
                .WithMany(u => u.UsuariosCondominios)
                .HasForeignKey(uc => uc.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsuarioCondominio>()
                .HasOne(uc => uc.Condominio)
                .WithMany()
                .HasForeignKey(uc => uc.IdCondominio)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // ÍNDICES ÚNICOS
            // ==========================================

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Nombre)
                .IsUnique();

            modelBuilder.Entity<ComprobantePago>()
                .HasIndex(c => c.IdPagoCuota)
                .IsUnique();

            modelBuilder.Entity<ComprobantePago>()
                .HasIndex(c => c.NumeroComprobante)
                .IsUnique();

            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => m.NumeroMovimiento)
                .IsUnique();

            modelBuilder.Entity<CuentaBancaria>()
                .HasIndex(c => new { c.IdCondominio, c.NumeroCuenta })
                .IsUnique();

            modelBuilder.Entity<Cuota>()
                .HasIndex(c => new { c.IdDomicilio, c.Anio, c.Mes })
                .IsUnique();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AplicarAuditoria();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            AplicarAuditoria();
            return base.SaveChanges();
        }

        private void AplicarAuditoria()
        {
            var entries = ChangeTracker.Entries<EntidadAuditable>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    // Asigna fecha y hora en el instante exacto de la creación
                    entry.Entity.FechaCreacion = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    // Asigna fecha y hora de la edición y evita sobreescribir la de creación
                    entry.Entity.FechaModificacion = DateTime.Now;
                    entry.Property(p => p.FechaCreacion).IsModified = false;
                }
            }
        }
    }
}