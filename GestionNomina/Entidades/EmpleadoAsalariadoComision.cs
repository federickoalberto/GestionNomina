using GestionNomina.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.Entidades
{
    public sealed class EmpleadoAsalariadoComision: EmpleadoComision
    {
        
        public decimal SalarioBase { get; set; }
        public decimal Bonificacion { get; set; }

    }
}
