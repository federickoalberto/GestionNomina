using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Entidades;
using GestionNomina.Helpers;

namespace GestionNomina.DAO
{
    public sealed class EmpleadoAsalariadoComisionDao : BaseDao<EmpleadoAsalariadoComision>
    {
        public override void Agregar(EmpleadoAsalariadoComision entidad)
        {
            Console.Clear();
            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine("\t\t\t\tEmpleado Asalariado con Comisión");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.Write("1.- Nombre: ");
            entidad.Nombre = Console.ReadLine();
            Console.Write("2.- Ventas: ");
            entidad.Ventas = Convert.ToDecimal(Console.ReadLine());
            entidad.SalarioBase = Tarifa.SalarioBase;
            entidad.Comision = Calculadora.CalculoComision(entidad.Ventas);
            entidad.Bonificacion = Calculadora.CalculoBonificacion(entidad.SalarioBase);
            entidad.PagoTotal = entidad.SalarioBase + entidad.Comision + entidad.Bonificacion;
            Console.WriteLine("\nDetalle del Pago -----> Salario Base: " + entidad.SalarioBase.ToString("N2") +
                              "\n                        Ventas: " + entidad.Ventas.ToString("N2") +
                              "\n                        Comisión por ventas: " + entidad.Comision.ToString("N2") +
                              "\n                        Bonificación (10% sueldo base): " + entidad.Bonificacion.ToString("N2") +
                              "\n                        Pago Total: " + entidad.PagoTotal.ToString("N2"));
            Console.WriteLine("\nPresione una tecla para continuar....");
            Console.ReadKey();
            Program.empleados.Add(entidad);
        }
    }
}
