using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;

namespace Recuperacion.Clases
{
    [Serializable]
    internal class Proveedor
    {
        private int proveedorId;
        private string ruc;
        private string nombre;
        private string direccion;
        private string telefono;
        private string email;
        private DateTime fechaRegistro;
        private bool activo;
        private int cantidadPedidos;                 
        private decimal totalCompras;                
        private int antiguedadDias;                  
        private string estadoProveedor;              

        public Proveedor(int id, string ruc, string nombre, string direccion, string telefono, string email, DateTime fechaRegistro, bool activo, int cantidadPedidos, decimal totalCompras)
        {
            int secuencialGeneradoProveedor = BaseDeDatos.BaseDatosProveedor.Count() + 1;
            this.proveedorId = id;
            this.ruc = ruc;
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.email = email;
            this.fechaRegistro = fechaRegistro;
            this.activo = activo;
            this.cantidadPedidos = cantidadPedidos;
            this.totalCompras = totalCompras;
            this.antiguedadDias = (DateTime.Now - fechaRegistro).Days;
            this.estadoProveedor = (activo ? ((antiguedadDias > 365) ? "Antiguo" : "Nuevo") : "Inactivo");
        }

        public void ImprimirProveedor()
        {
            Console.WriteLine("ID Proveedor: " + proveedorId);
            Console.WriteLine("RUC: " + ruc);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Dirección: " + direccion);
            Console.WriteLine("Teléfono: " + telefono);
            Console.WriteLine("Email: " + email);
            Console.WriteLine("Fecha de Registro: " + fechaRegistro.ToShortDateString());
            Console.WriteLine("Activo: " + (activo ? "Sí" : "No"));
            Console.WriteLine("Cantidad de Pedidos: " + cantidadPedidos);
            Console.WriteLine("Total Compras: $" + totalCompras);
            Console.WriteLine("Antigüedad (días): " + antiguedadDias);
            Console.WriteLine("Estado del Proveedor: " + estadoProveedor);
        }

        
        public string GetRuc()
        {
            return ruc;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public string ActualizarRuc(string nuevoRuc)
        {
            this.ruc = nuevoRuc;
            return "RUC actualizado a: " + nuevoRuc;
        }

        public string ActualizarNombre(string nuevoNombre)
        {
            this.nombre = nuevoNombre;
            return "Nombre actualizado a: " + nuevoNombre;
        }

        public string ActualizarDireccion(string nuevaDireccion)
        {
            this.direccion = nuevaDireccion;
            return "Dirección actualizada a: " + nuevaDireccion;
        }

        public string ActualizarTelefono(string nuevoTelefono)
        {
            this.telefono = nuevoTelefono;
            return "Teléfono actualizado a: " + nuevoTelefono;
        }

        public string ActualizarEmail(string nuevoEmail)
        {
            this.email = nuevoEmail;
            return "Email actualizado a: " + nuevoEmail;
        }

        public string ActualizarFechaRegistro(DateTime nuevaFechaRegistro)
        {
            this.fechaRegistro = nuevaFechaRegistro;
            this.antiguedadDias = (DateTime.Now - nuevaFechaRegistro).Days;
            this.estadoProveedor = (activo ? ((antiguedadDias > 365) ? "Antiguo" : "Nuevo") : "Inactivo");
            return "Fecha de registro actualizada a: " + nuevaFechaRegistro.ToShortDateString();
        }

        public string ActualizarActivo(bool nuevoEstado)
        {
            this.activo = nuevoEstado;
            this.estadoProveedor = (activo ? ((antiguedadDias > 365) ? "Antiguo" : "Nuevo") : "Inactivo");
            return "Estado activo actualizado a: " + (nuevoEstado ? "Sí" : "No");
        }

        public string ActualizarCantidadPedidos(int nuevaCantidadPedidos)
        {
            this.cantidadPedidos = nuevaCantidadPedidos;
            return "Cantidad de pedidos actualizada a: " + nuevaCantidadPedidos;
        }

        public string ActualizarTotalCompras(decimal nuevoTotalCompras)
        {
            this.totalCompras = nuevoTotalCompras;
            return "Total de compras actualizado a: $" + nuevoTotalCompras;
        }

        public int GetProveedorId()
        {
            return proveedorId;
        }


    }
}
