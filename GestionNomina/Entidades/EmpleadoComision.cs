using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.Entidades
{
    public class EmpleadoComision: BaseEmpleado
    {
        public decimal Ventas { get; set; }
        public decimal Comision { get; set; }

    }
}
