using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]

    public class Cliente
    {
        private int id;
        private string cedulaCliente;
        private string nombres;
        private string apellidos;
        private DateTime fechaNacimiento;
        private string correo;
        private int comprasRealizadas;
        private int montoTotalCompras;
        private bool miembroClubmas;
        private string nombreCompleto;
        private int edad;
        private int promedioGastos;
        private int puntosFidelidad;


        public Cliente(int id, string cedulaCliente, string nombres, string apellidos, DateTime fechaNacimiento, string correo, int comprasRealizadas, int montoTotalCompras, bool miembroClubmas)
        {
            int secuencialGenerado = BaseDeDatos.BaseDatosClientes.Count() + 1;

            this.id = secuencialGenerado;
            this.cedulaCliente = cedulaCliente;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.correo = correo;
            this.comprasRealizadas = comprasRealizadas;
            this.montoTotalCompras = montoTotalCompras;
            this.miembroClubmas = miembroClubmas;
            this.nombreCompleto = this.nombres + " " + this.apellidos;
            this.edad = DateTime.Now.Year - this.fechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < this.fechaNacimiento.DayOfYear)
            {
                this.edad--;
            }
            this.promedioGastos = comprasRealizadas > 0 ? montoTotalCompras / comprasRealizadas : 0;
            this.puntosFidelidad = this.montoTotalCompras / 10;  // 1 punto por cada $10 gastados

            BaseDeDatos.BaseDatosClientes.Add(this);


        }

        public void ImprimirCliente()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Cédula: " + cedulaCliente);
            Console.WriteLine("Nombres: " + nombres);
            Console.WriteLine("Apellidos: " + apellidos);
            Console.WriteLine("Fecha de Nacimiento: " + fechaNacimiento);
            Console.WriteLine("Correo: " + correo);
            Console.WriteLine("Compras Realizadas: " + comprasRealizadas);
            Console.WriteLine("Monto Total de Compras: " + montoTotalCompras);
            Console.WriteLine("Miembro de Club Más: " + miembroClubmas);
            Console.WriteLine("Nombres Completos: " + nombreCompleto);
            Console.WriteLine("Edad: " + edad);
            Console.WriteLine("Promedio de Gastos: " + promedioGastos);
            Console.WriteLine("Puntos Club Más: " + puntosFidelidad);

        }
        public string getCedula()
        {
            return cedulaCliente;
        }

        public string setCedula()
        {
            return cedulaCliente;
        }
        public void ObtenerFechaNacimiento(DateTime fechaNacimientoActual)
        {
            this.fechaNacimiento = fechaNacimientoActual;
            this.edad = DateTime.Now.Year - this.fechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < this.fechaNacimiento.DayOfYear)
            {
                this.edad--;
            }
        }


        public void ActualizarMontoCompras(int nuevoMontoCompras)
        {
            this.montoTotalCompras = nuevoMontoCompras;
        }


        public void ActualizarComprasRealizadas(int nuevoComprasRealizadas)
        {
            this.comprasRealizadas = nuevoComprasRealizadas;
        }


        public void getId()
        {
            Console.WriteLine("ID: " + id);
        }
    }
}