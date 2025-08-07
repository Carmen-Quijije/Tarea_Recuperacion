using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]
    public class Producto
    {
        private int p_id;
        private string codigoProducto;
        private string nombreProducto;
        private string descripcion;
        private DateTime fechaIngreso;
        private decimal precioUnitario;
        private int cantidadDisponible;
        private bool estadoProducto;
        private decimal precioConDescuento;
        private int antiguedadProducto;
        private string estadoTexto;
        private int stockTotal;

        public Producto(int p_id, string codigoProducto, string nombreProducto, string descripcion, DateTime fechaIngreso, decimal precioUnitario, int cantidadDisponible, bool estadoProducto)
        {
            int secuencialGeneradoProducto = Recuperacion.Base.BaseDeDatos.BaseDatosProductos.Count() + 1;

            this.p_id = p_id;
            this.codigoProducto = codigoProducto;
            this.nombreProducto = nombreProducto;
            this.descripcion = descripcion;
            this.fechaIngreso = fechaIngreso;
            this.precioUnitario = precioUnitario;
            this.cantidadDisponible = cantidadDisponible;
            this.estadoProducto = estadoProducto;
            this.antiguedadProducto = DateTime.Now.Year - fechaIngreso.Year;
            if (DateTime.Now.DayOfYear < fechaIngreso.DayOfYear)
            {
                this.antiguedadProducto--;
            }
            this.precioConDescuento = (this.antiguedadProducto > 1) ? precioUnitario * 2.0m : precioUnitario;
            this.estadoTexto = estadoProducto ? "Disponible" : "Agotado";
            this.stockTotal = cantidadDisponible;

            BaseDeDatos.BaseDatosProductos.Add(this);
                                   
        }

        public void ImprimirProducto()
        {
            Console.WriteLine("ID: " + p_id);
            Console.WriteLine("Código Producto: " + codigoProducto);
            Console.WriteLine("Nombre Producto: " + nombreProducto);
            Console.WriteLine("Descripción: " + descripcion);
            Console.WriteLine("Fecha Ingreso: " + fechaIngreso.ToShortDateString());
            Console.WriteLine("Precio Unitario: $" + precioUnitario);
            Console.WriteLine("Cantidad Disponible: " + cantidadDisponible);
            Console.WriteLine("Estado Producto: " + estadoTexto);
            Console.WriteLine("Antigüedad del Producto (años): " + antiguedadProducto);
            Console.WriteLine("Precio con Descuento (si aplica): $" + precioConDescuento);
            Console.WriteLine("Stock Total: " + stockTotal);
        }

        public string getCodigoProducto()
        {
            return codigoProducto;
        }

        public string setCodigoProducto(string codigoProducto)
        {
            this.codigoProducto = codigoProducto;
            return this.codigoProducto;
        }

        public string actualizarCantidad(int nuevaCantidad)
        {
            this.cantidadDisponible = nuevaCantidad;
            return "Cantidad actualizada a: " + this.cantidadDisponible;
        }

        public string actualizarPrecioUnitario(decimal nuevoPrecioUnitario)
        {
            this.precioUnitario = nuevoPrecioUnitario;
            return "Precio actualizado a: $" + this.precioUnitario;
        }

        public string ActualizarFechaIngreso(DateTime nuevaFechaIngreso)
        {
            this.fechaIngreso = nuevaFechaIngreso;
            this.antiguedadProducto = DateTime.Now.Year - nuevaFechaIngreso.Year;
            if (DateTime.Now.DayOfYear < nuevaFechaIngreso.DayOfYear)
            {
                this.antiguedadProducto--;
            }
            this.precioConDescuento = (this.antiguedadProducto > 1) ? precioUnitario * 2.0m : precioUnitario;
            return "Fecha de ingreso actualizada a: " + this.fechaIngreso.ToShortDateString() + " | Antigüedad del producto: " + this.antiguedadProducto + " años | Precio con descuento (si aplica): $" + this.precioConDescuento;
        }
        public void getId()
        {
            Console.WriteLine("ID: " + p_id);
        }
    }
}
