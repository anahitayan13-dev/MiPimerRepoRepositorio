using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApliUtn.Entidades
{
    public class FacturaDetalle
    {
        [Key]
        public int Id { get; set; } //PK
        public double PrecioUnitario { get; set; }
        public double Subtotal { get; set; }
        public double IVA { get; set; }
        public double Total { get; set; }
        public int FacturaId { get; set; } //FK     
        public int ProductoId { get; set; } //FK                                   
        public int Cantidad { get; set; } //FK
        public Factura Factura { get; set; } //Navigation property       
        public Producto Producto { get; set; } //Navigation property
    }
}
