using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.Entidades;

namespace GestionNomina.Helpers
{
    public static class GeneradorNomina
    {
        public static void GenerarNomina(List<object> empleados)
        {
            decimal totalNomina = 0;

            Console.Clear();
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine("\t\t\tGeneración de Nómina");
            Console.WriteLine("----------------------------------------------------------------------");
            if (empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }
            foreach (var empleado in empleados)
            {
                if (empleado is EmpleadoAsalariado asalariado)
                {
                    Console.WriteLine($"\nNombre: {asalariado.Nombre}  "
                                      + "Tipo: Empleado Asalariado   "
                                      + $"Salario Fijo: {asalariado.SalarioFijo:N2}   "
                                      + $"Total a Pagar: {asalariado.PagoTotal:N2}");

                    totalNomina += asalariado.PagoTotal;
                }
                else if (empleado is EmpleadoAsalariadoComision asalariadoComision)
                {
                    Console.WriteLine($"\nNombre: {asalariadoComision.Nombre}  "
                                      + "Tipo: Empleado Asalariado con Comisión   "
                                      + $"Salario Fijo: {asalariadoComision.SalarioBase:N2}  "
                                      + $"Comisión: {asalariadoComision.Comision:N2}  "
                                      + $"Total a Pagar: {asalariadoComision.PagoTotal:N2}");

                    totalNomina += asalariadoComision.PagoTotal;
                }
                else if (empleado is EmpleadoComision comision)
                {
                    Console.WriteLine($"\nNombre: {comision.Nombre}  "
                                      + "Tipo: Empleado Comisión   "
                                      + $"Ventas Totales: {comision.Ventas:N2}  "
                                      + $"Comisión: {comision.Comision:N2}  "
                                      + $"Total a Pagar: {comision.PagoTotal:N2}");

                    totalNomina += comision.PagoTotal;
                }
                else if (empleado is EmpleadoHora hora)
                {
                    Console.WriteLine($"\nNombre: {hora.Nombre}  "
                                      + "Tipo: Empleado por Hora   "
                                      + $"Horas Trabajadas: {hora.HorasTrabajadas}  "
                                      + $"Total a Pagar: {hora.PagoTotal:N2}");

                    totalNomina += hora.PagoTotal;
                }
            }

            Console.WriteLine("\n----------------------------------------------------------------------");
            Console.WriteLine($"\nTotal de la Nómina: {totalNomina:N2}");
            Console.WriteLine("\nNómina generada exitosamente.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
