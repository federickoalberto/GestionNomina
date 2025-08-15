using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.Entidades
{
    public abstract class BaseEmpleado
    {
        public string Nombre { get; set; }
        public decimal PagoTotal { get; set; }
        
    }
}
