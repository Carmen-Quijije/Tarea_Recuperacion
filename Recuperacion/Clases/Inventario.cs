using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]
    public class Inventario
    {
        private int inventarioId;
        private string codigoProducto;
        private string nombreProducto;
        private int cantidadActual;
        private int cantidadMinima;
        private int cantidadMaxima;
        private DateTime fechaUltimoIngreso;
        private bool productoVencido;
        private int diferenciaStock;
        private int stockDisponible;
        private int diasDesdeUltimoIngreso;
        private string estadoStock;

        public Inventario(string codigoProducto, string nombreProducto, int cantidadActual, int cantidadMinima, int cantidadMaxima, DateTime fechaUltimoIngreso, bool productoVencido)
        {
            this.inventarioId = BaseDeDatos.BaseDatosInventario.Count() + 1;
            this.codigoProducto = codigoProducto;
            this.nombreProducto = nombreProducto;
            this.cantidadActual = cantidadActual;
            this.cantidadMinima = cantidadMinima;
            this.cantidadMaxima = cantidadMaxima;
            this.fechaUltimoIngreso = fechaUltimoIngreso;
            this.productoVencido = productoVencido;
            this.diferenciaStock = cantidadActual - cantidadMinima;
            this.stockDisponible = cantidadMaxima - cantidadActual;
            this.diasDesdeUltimoIngreso = (DateTime.Now - fechaUltimoIngreso).Days;
            this.estadoStock = productoVencido ? "Vencido" : (cantidadActual < cantidadMinima ? "Bajo" : (cantidadActual > cantidadMaxima ? "Excedente" : "Óptimo"));

            BaseDeDatos.BaseDatosInventario.Add(this);
        }

        public void ImprimirInventario()
        {
            Console.WriteLine("ID Inventario: " + inventarioId);
            Console.WriteLine("Código Producto: " + codigoProducto);
            Console.WriteLine("Nombre Producto: " + nombreProducto);
            Console.WriteLine("Cantidad Actual: " + cantidadActual);
            Console.WriteLine("Cantidad Mínima: " + cantidadMinima);
            Console.WriteLine("Cantidad Máxima: " + cantidadMaxima);
            Console.WriteLine("Fecha Último Ingreso: " + fechaUltimoIngreso.ToShortDateString());
            Console.WriteLine("Producto Vencido: " + (productoVencido ? "Sí" : "No"));
            Console.WriteLine("Diferencia de Stock: " + diferenciaStock);
            Console.WriteLine("Stock Disponible: " + stockDisponible);
            Console.WriteLine("Días desde Último Ingreso: " + diasDesdeUltimoIngreso);
            Console.WriteLine("Estado del Stock: " + estadoStock);
        }
        public int GetInventarioId()
        {
            return inventarioId;
        }
        public string GetCodigoProducto()
        {
            return codigoProducto;
        }

        public string setCodigoProducto(string codigoProducto)
        {
            this.codigoProducto = codigoProducto;
            return this.codigoProducto;
        }

        public string GetNombreProducto()
        {
            return nombreProducto;
        }

        public string SetNombreProducto(string nombreProducto)
        {
            this.nombreProducto = nombreProducto;
            return this.nombreProducto;
        }

        public int GetCantidadActual()
        {
            return cantidadActual;
        }

        public int SetCantidadActual(int cantidadActual)
        {
            this.cantidadActual = cantidadActual;
            return this.cantidadActual;
        }

        public string ActualizarCantidad(int nuevaCantidad)
        {
            if (nuevaCantidad < 0)
            {
                return "La cantidad no puede ser negativa.";
            }
            this.cantidadActual = nuevaCantidad;
            this.diferenciaStock = cantidadActual - cantidadMinima;
            this.stockDisponible = cantidadMaxima - cantidadActual;
            this.estadoStock = productoVencido ? "Vencido" : (cantidadActual < cantidadMinima ? "Bajo" : (cantidadActual > cantidadMaxima ? "Excedente" : "Óptimo"));
            return "Cantidad actualizada correctamente.";

        }

        public string ActualizarFechaUltimoIngreso(DateTime nuevaFecha)
        {
            if (nuevaFecha > DateTime.Now)
            {
                return "La fecha no puede ser futura.";
            }
            this.fechaUltimoIngreso = nuevaFecha;
            this.diasDesdeUltimoIngreso = (DateTime.Now - fechaUltimoIngreso).Days;
            return "Fecha de último ingreso actualizada correctamente.";
        }

        public string ActualizarCodigoProducto(string nuevoCodigo)
        {
            if (string.IsNullOrWhiteSpace(nuevoCodigo))
            {
                return "El código del producto no puede estar vacío.";
            }
            this.codigoProducto = nuevoCodigo;
            return "Código de producto actualizado correctamente.";
        }

        public string ActualizarNombreProducto(string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                return "El nombre del producto no puede estar vacío.";
            }
            this.nombreProducto = nuevoNombre;
            return "Nombre de producto actualizado correctamente.";
        }

        public int GetId()
        {
            return inventarioId;
        }
        

    }
}
