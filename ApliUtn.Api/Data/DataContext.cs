using Microsoft.EntityFrameworkCore;
using ApliUtn.Entidades;


namespace ApliUtn.Api.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Cliente> Cliente { get; set; } = default!;
        public DbSet<Factura> Factura { get; set; } = default!;
        public DbSet<FacturaDetalle> FacturaDetalle { get; set; } = default!;
        public DbSet<Producto> Producto { get; set; } = default!;
        public DbSet<Proveedor> Proveedor { get; set; } = default!;
    }
}