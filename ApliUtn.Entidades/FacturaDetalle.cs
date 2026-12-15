using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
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
        [JsonIgnore]
        public Factura? Factura { get; set; } //Navigation property       
        [JsonIgnore]
        public Producto? Producto { get; set; } //Navigation property
        [JsonIgnore]
        public List<FacturaDetalle>? FacturaDetalles { get; set; }
    }
       
}
