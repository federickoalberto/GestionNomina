using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.Helpers
{
    public static class Tarifa
    {
        public static decimal SalarioFijoSemanal;
        public static decimal SalarioPorHora;
        public static decimal SalarioHorasExtras;
        public static decimal PorcentajeVenta;
        public static decimal SalarioBase;
        public static decimal PorcentajeSalarioBase;

        public static void InicializarTarifa()
        {
            SalarioFijoSemanal = 15000;
            SalarioPorHora = 500; 
            SalarioHorasExtras = 250;
            PorcentajeVenta = 0.08m; 
            SalarioBase = 10000; 
            PorcentajeSalarioBase = 0.10m; 
        }
    }
}
