using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApliUtn.Entidades
{
    public class Producto
    {
        [Key]
        public int Id { get; set; } //PK
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public String UnidadMedida { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        public String Clasificacion { get; set; }
    }
}
