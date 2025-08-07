using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]
    public class Empleado
    {
        private int e_id;
        private string cedulaEmpleado;
        private string nombresEmpleado;
        private string apellidosEmpleado;
        private string cargo;
        private DateTime fechaContratacion;
        private decimal salario; 
        private int horasExtra; 
        private bool estadoEmpleado;
        private string nombreCompletoEmpleado;
        public decimal salarioBruto;
        public int antiguedad;
        public decimal valorHorasExtras;

        public Empleado(int e_id, string cedulaEmpleado, string nombresEmpleado, string apellidosEmpleado, string cargo, DateTime fechaContratacion, decimal salario, int horasExtra, bool estadoEmpleado)
        {
            int secuencialGeneradoEmpleado = BaseDeDatos.BaseDatosEmpleados.Count() + 1;

            this.e_id = secuencialGeneradoEmpleado;
            this.cedulaEmpleado = cedulaEmpleado;
            this.nombresEmpleado = nombresEmpleado;
            this.apellidosEmpleado = apellidosEmpleado;
            this.cargo = cargo;
            this.fechaContratacion = fechaContratacion;
            this.salario = salario;
            this.horasExtra = horasExtra;
            this.estadoEmpleado = estadoEmpleado;
            this.nombreCompletoEmpleado = nombresEmpleado + " " + apellidosEmpleado;
            this.antiguedad = DateTime.Now.Year - fechaContratacion.Year;
            if (DateTime.Now.DayOfYear < fechaContratacion.DayOfYear)
            {
                this.antiguedad--;
            }
            this.valorHorasExtras = (salario / 160) * 4.5m;
            this.salarioBruto = salario + valorHorasExtras;

            BaseDeDatos.BaseDatosEmpleados.Add(this);


        }

        public void ImprimirEmpleado()
        {
            Console.WriteLine("ID: " + e_id);
            Console.WriteLine("Cédula: " + cedulaEmpleado);
            Console.WriteLine("Nombres : " + nombresEmpleado);
            Console.WriteLine("Apellidos: " + apellidosEmpleado);
            Console.WriteLine("Cargo: " + cargo);
            Console.WriteLine("Fecha de Contratación: " + fechaContratacion.ToShortDateString());
            Console.WriteLine("Salario: " + salario.ToString("C2"));
            Console.WriteLine("Horas Extra: " + horasExtra);
            Console.WriteLine("Estado del Empleado: " + (estadoEmpleado ? "Activo" : "Inactivo"));
            Console.WriteLine("Nombre Completo: " + nombreCompletoEmpleado);
            Console.WriteLine("Antigüedad: " + antiguedad + " años");
            Console.WriteLine("Valor de Horas Extras: " + valorHorasExtras.ToString("C2"));
            Console.WriteLine("Salario Bruto: " + salarioBruto.ToString("C2"));

        }

        public string getCedulaEmpleado()
        {
            return cedulaEmpleado;
        }

        public string setCedulaEmpleado()
        {
            return cedulaEmpleado;
            
        }

        public string ActualizarCargo(string nuevoCargo)
        {
            this.cargo = nuevoCargo;
            return cargo;
        }
        

        public void ActualizarSalario(int nuevoSalario)
        {
            this.salario = nuevoSalario;
        }


        public void ActualizarHorasExtra(int nuevoHorasExtra)
        {
            this.horasExtra = nuevoHorasExtra;
        }


        public void ActualizarEstadoEmpleado(bool nuevoEstado)
        {
            this.estadoEmpleado = nuevoEstado;
        }


        public void getId()
        {
            Console.WriteLine("ID: " + e_id);
        }


    }
}
