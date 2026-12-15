using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApliUtn.Entidades
{
    public class Factura
    {
        [Key]
        public int Id { get; set; } //PK
        public int NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public double SubtotalFactura { get; set; }
        public double IVA { get; set; }
        public double Total { get; set; }
        public String Autorizacion { get; set; }
        public String ClaveAcceso { get; set; }
        public int ProveedorId { get; set; } //FK
        public int ClienteId { get; set; } //FK
        public Cliente? Cliente { get; set; } //Navigation property
        public Proveedor? Proveedor { get; set; } //Navigation property
    }
}
