using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Entidades;
using GestionNomina.Helpers;

namespace GestionNomina.DAO
{
    public sealed class EmpleadoComisionDao : BaseDao<EmpleadoComision>
    {
        public override void Agregar(EmpleadoComision entidad)
        {
            Console.Clear();
            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine("\t\t\t\tEmpleado Comisión");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.Write("1.- Nombre: ");
            entidad.Nombre = Console.ReadLine();
            Console.Write("2.- Ventas: ");
            entidad.Ventas = Convert.ToDecimal(Console.ReadLine());
            entidad.Comision = Calculadora.CalculoComision(entidad.Ventas);
            entidad.PagoTotal = entidad.Comision;
            Console.WriteLine("\nDetalle del Pago -----> Ventas: " + entidad.Ventas.ToString("N2") +
                              "\n                        Comisión por ventas: " + entidad.Comision.ToString("N2") +
                              "\n                        Pago Total: " + entidad.PagoTotal.ToString("N2"));
            Console.WriteLine("\nPresione una tecla para continuar....");
            Console.ReadKey();
            Program.empleados.Add(entidad);
        }
    }
}
