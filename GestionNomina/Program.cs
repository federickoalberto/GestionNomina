using GestionNomina.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionNomina.DAO;
using GestionNomina.Entidades;

namespace GestionNomina
{
    public static class Program
    {
        public static List<object> empleados = new List<object>();
        static void Main(string[] args)
        {
            Tarifa.InicializarTarifa();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\t\t\tGestion de Nómina");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\n----------------------------------------------------------------------");
                Console.WriteLine("\t\t\t\tMenú");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\t\t1.- Agregar Empleado Asalariado");
                Console.WriteLine("\t\t2.- Agregar Empleado Asalariado con Comisión");
                Console.WriteLine("\t\t3.- Agregar Empleado Comisión");
                Console.WriteLine("\t\t4.- Agregar Empleado Hora");
                Console.WriteLine("\t\t5.- Generar Nomina");
                Console.WriteLine("\t\t6.- Salir");

                int op = 0;

                Console.WriteLine("\nElija una opción");
                op = Convert.ToInt16(Console.ReadLine());

                switch (op)
                {

                    case 1:
                        
                        EmpleadoAsalariado empleadoAs = new EmpleadoAsalariado();
                        EmpleadoAsalariaoDao asalariaoDao = new EmpleadoAsalariaoDao();
                        asalariaoDao.Agregar(empleadoAs);
                        break;
                    case 2:

                        EmpleadoAsalariadoComision empleadoAsCom = new EmpleadoAsalariadoComision();
                        EmpleadoAsalariadoComisionDao asalariadoComisionDao = new EmpleadoAsalariadoComisionDao();
                        asalariadoComisionDao.Agregar(empleadoAsCom);
                        break;
                    case 3:

                        EmpleadoComision empleadoCom = new EmpleadoComision();
                        EmpleadoComisionDao comisionDao = new EmpleadoComisionDao();
                        comisionDao.Agregar(empleadoCom);
                        break;
                    case 4:

                        EmpleadoHora empleadoHora = new EmpleadoHora();
                        EmpleadoHoraDao horaDao = new EmpleadoHoraDao();
                        horaDao.Agregar(empleadoHora);
                        break;
                    case 5:
                        GeneradorNomina.GenerarNomina(empleados);
                        break;
                    case 6:
                        Environment.Exit(0);
                        break;
                }
            }
        }
    }
}
