using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Helpers;

namespace GestionNomina.Entidades
{
    public sealed class EmpleadoAsalariado: BaseEmpleado
    {
        public decimal SalarioFijo { get; set; }
    }
}
