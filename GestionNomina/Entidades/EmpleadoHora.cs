using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Helpers;

namespace GestionNomina.Entidades
{
    public sealed class EmpleadoHora : BaseEmpleado
    {
        public int HorasTrabajadas { get; set; }
        public decimal PagoHorasTrabajadas { get; set; }
        public decimal PagoAdicional { get; set; }

    }
}
