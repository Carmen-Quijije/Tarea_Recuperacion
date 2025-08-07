using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]

    public class Factura
    {
        private int f_id;
        private string numeroFactura;
        private string cedulaCliente;
        private string nombreCliente;
        private DateTime fechaEmision;
        private bool estadoFactura;
        private decimal subtotal;
        private decimal porcentajeIva;
        private decimal valorIva;
        private decimal totalFactura;
        private int antiguedadFactura;
        private string estado;

        public Factura(int f_id, string numeroFactura, string cedulaCliente, string nombreCliente, DateTime fechaEmision, bool estadoFactura, decimal subtotal, decimal porcentajeIva, decimal valorIva, decimal totalFactura, int antiguedadFactura, string estado)
        {
            int secuencialGeneradoFactura = BaseDeDatos.BaseDatosFacturas.Count() + 1;
            string secuencianumeroFactura = BaseDeDatos.BaseDatosFacturas.Count() > 0000 ? (BaseDeDatos.BaseDatosFacturas.Last().numeroFactura + 1).ToString() : "0001";


            this.f_id = secuencialGeneradoFactura;
            this.numeroFactura = secuencianumeroFactura;
            this.cedulaCliente = cedulaCliente;
            this.nombreCliente = nombreCliente;
            this.fechaEmision = fechaEmision;
            this.estadoFactura = estadoFactura;
            this.subtotal = subtotal;
            this.porcentajeIva = porcentajeIva;
            this.valorIva = subtotal * (porcentajeIva / 100);
            this.totalFactura = subtotal + valorIva;
            this.antiguedadFactura = DateTime.Now.Year - fechaEmision.Year;
            if (DateTime.Now.DayOfYear < fechaEmision.DayOfYear)
                this.antiguedadFactura--;
            this.estado = estadoFactura ? "Pagada" : "Pendiente";

            BaseDeDatos.BaseDatosFacturas.Add(this);

        }

        public void ImprimirFactura()
        {
            Console.WriteLine("ID: " + f_id);
            Console.WriteLine("Número de Factura: " + numeroFactura);
            Console.WriteLine("Cédula del Cliente: " + cedulaCliente);
            Console.WriteLine("Nombre del Cliente: " + nombreCliente);
            Console.WriteLine("Fecha de Emisión: " + fechaEmision.ToShortDateString());
            Console.WriteLine("Estado de la Factura: " + estado);
            Console.WriteLine("Subtotal: $" + subtotal);
            Console.WriteLine("Porcentaje IVA: " + porcentajeIva + "%");
            Console.WriteLine("Valor IVA: $" + valorIva);
            Console.WriteLine("Total de la Factura: $" + totalFactura);
            Console.WriteLine("Antigüedad de la Factura: " + antiguedadFactura + " años");

        }

        
        public string getCedulaCliente()
        {
            return numeroFactura;
        }

        public string setCedulaCliente(string cedulaCliente)
        {
            this.cedulaCliente = cedulaCliente;
            return this.numeroFactura;
        }
        public string getNumeroFactura()
        {
            return numeroFactura;
        }

        public string setNumeroFactura(string numeroFactura)
        {
            this.numeroFactura = numeroFactura;
            return this.numeroFactura;
        }

        public string ActualizarCedulaCliente(string nuevaCedula)
        {
            this.cedulaCliente = nuevaCedula;
            return $"Cédula del cliente actualizada a: {this.cedulaCliente}";
        }

        public string ActualizarNombreCliente(string nuevoNombre)
        {
            this.nombreCliente = nuevoNombre;
            return $"Nombre del cliente actualizado a: {this.nombreCliente}";
        }
               
        public string ActualizarSubtotal(decimal nuevoSubtotal)
        {
            this.subtotal = nuevoSubtotal;
            this.valorIva = this.subtotal * (this.porcentajeIva / 100);
            this.totalFactura = this.subtotal + this.valorIva;
            return $"Subtotal actualizado a: ${this.subtotal}, Total de la factura actualizado a: ${this.totalFactura}";
        }


        public string ActualizarPorcentajeIva(decimal nuevoPorcentajeIva)
        {
            this.porcentajeIva = nuevoPorcentajeIva;
            this.valorIva = this.subtotal * (this.porcentajeIva / 100);
            this.totalFactura = this.subtotal + this.valorIva;
            return $"Porcentaje IVA actualizado a: {this.porcentajeIva}%, Total de la factura actualizado a: ${this.totalFactura}";
        }

        public int GetId()
        {
            return f_id;
        }


    }
}
