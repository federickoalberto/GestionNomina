using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.Helpers
{
    public static class Calculadora
    {
        public static decimal CalculoComision(decimal ventas)
        {
            decimal comision = ventas * Tarifa.PorcentajeVenta;
            return comision;
        }

        public static decimal CalculoBonificacion(decimal sueldobase)
        {
            decimal bonificacion = sueldobase * Tarifa.PorcentajeSalarioBase;
            return bonificacion;
        }

        public static decimal CalculoHorasTrabajadas(int horastrabajadas)
        {
            decimal pagoHora = 0;
            if (horastrabajadas <=40)
            {
                pagoHora = horastrabajadas * Tarifa.SalarioPorHora;
                return pagoHora;
            }
            else
            {
                pagoHora = 40 * Tarifa.SalarioPorHora;
                return pagoHora;
            }
        }
        public static decimal CalculoPagoAdicional(int horastrabajadas)
        {
            decimal pagoadicional = 0;
            if (horastrabajadas <= 40)
            {
                return pagoadicional;
                
            }
            else
            {
                int horasextras = horastrabajadas - 40;
                pagoadicional = horasextras * Tarifa.SalarioHorasExtras;
                return pagoadicional;
            }
            
        }
    }
}
