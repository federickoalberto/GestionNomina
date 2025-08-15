using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Entidades;
using GestionNomina.Helpers;

namespace GestionNomina.DAO
{
    public sealed class EmpleadoHoraDao : BaseDao<EmpleadoHora>
    {
        public override void Agregar(EmpleadoHora entidad)
        {
            Console.Clear();
            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine("\t\t\t\tEmpleado por Hora");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.Write("1.- Nombre: ");
            entidad.Nombre = Console.ReadLine();
            Console.Write("2.- Horas Trabajadas: ");
            entidad.HorasTrabajadas = Convert.ToInt32(Console.ReadLine());
            entidad.PagoHorasTrabajadas = Calculadora.CalculoHorasTrabajadas(entidad.HorasTrabajadas);
            entidad.PagoAdicional = Calculadora.CalculoPagoAdicional(entidad.HorasTrabajadas);
            entidad.PagoTotal = entidad.PagoHorasTrabajadas + entidad.PagoAdicional;
            Console.WriteLine("\nCalculo -----> Horas Trabajadas: " + entidad.HorasTrabajadas +
                              "\n               Pago por Horas Trabajadas: " + entidad.PagoHorasTrabajadas.ToString("N2") +
                              "\n               Pago Adicional (Mas de 40 horas): " + entidad.PagoAdicional.ToString("N2") +
                              "\n               Pago Total: " + entidad.PagoTotal.ToString("N2"));
            Console.WriteLine("\nPresione una tecla para continuar....");
            Console.ReadKey();
            Program.empleados.Add(entidad);
        }
    }
}
