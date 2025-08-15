using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Entidades;
using GestionNomina.Helpers;

namespace GestionNomina.DAO
{
    public sealed class EmpleadoAsalariaoDao : BaseDao<EmpleadoAsalariado>
    {
        public override void Agregar(EmpleadoAsalariado entidad)
        {
            Console.Clear();
            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine("\t\t\t\tEmpleado Asalariado");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.Write("1.- Nombre: ");
            entidad.Nombre = Console.ReadLine();
            entidad.SalarioFijo = Tarifa.SalarioFijoSemanal;
            entidad.PagoTotal = Tarifa.SalarioFijoSemanal;
            Console.WriteLine("\nDetalle del Pago -----> Salario Fijo Semanal: " + entidad.SalarioFijo.ToString("N2") +
                              "\n                        Pago Total: " + entidad.PagoTotal.ToString("N2"));
            Console.WriteLine("\nPresione una tecla para continuar....");
            Console.ReadKey();
            Program.empleados.Add(entidad);
        }
    }
}
