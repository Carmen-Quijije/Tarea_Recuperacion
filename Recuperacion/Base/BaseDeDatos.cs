using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Clases;

namespace Recuperacion.Base
{
    public static class BaseDeDatos
    {
        public static List<Cliente> BaseDatosClientes = new List<Cliente>();
        private static string BaseDatosDeClientes = "Clientes.dat";


        public static List<Empleado> BaseDatosEmpleados = new List<Empleado>();
        private static string BaseDatosDeEmpleados = "Empleados.dat";


        public static List<Producto> BaseDatosProductos = new List<Producto>();
        private static string BaseDatosDeProductos = "Productos.dat";


        public static List<Factura> BaseDatosFacturas = new List<Factura>();
        private static string BaseDatosDeFacturas = "Facturas.dat";


        public static List<Inventario> BaseDatosInventario = new List<Inventario>();
        private static string BaseDatosDeInventario = "Inventario.dat";

        public static List<Proveedor> BaseDatosProveedor = new List<Proveedor>();
        private static string BaseDatosDeProveedor = "Proveedores.dat";



        public static void guardarDatosEnArchivoProveedor()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeProveedor, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosProveedor);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoProveedor()
        {
            if (File.Exists(BaseDatosDeProveedor))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeProveedor, FileMode.Open);
                BaseDatosProveedor = (List<Proveedor>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }


        public static void guardarDatosEnArchivoInventario()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeInventario, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosInventario);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoInventario()
        {
            if (File.Exists(BaseDatosDeInventario))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeInventario, FileMode.Open);
                BaseDatosInventario = (List<Inventario>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }


        public static void guardarDatosEnArchivoFactura()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeFacturas, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosFacturas);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoFactura()
        {
            if (File.Exists(BaseDatosDeFacturas))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeFacturas, FileMode.Open);
                BaseDatosFacturas = (List<Factura>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }



        public static void guardarDatosEnArchivoProducto()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeProductos, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosProductos);
            archivoNuevo.Close();
        }


        public static void cargarDatosDesdeArchivoProducto()
        {
            if (File.Exists(BaseDatosDeProductos))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeProductos, FileMode.Open);
                BaseDatosProductos = (List<Producto>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }



        public static void guardarDatosEnArchivoEmpleado()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeEmpleados, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosEmpleados);
            archivoNuevo.Close();
        }


        public static void cargarDatosDesArchivoEmpleado()
        {
            if (File.Exists(BaseDatosDeEmpleados))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeEmpleados, FileMode.Open);
                BaseDatosEmpleados = (List<Empleado>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }



        public static void guardarDatosEnArchivoCliente()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(BaseDatosDeClientes, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosClientes);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoCliente()
        {
            if (File.Exists(BaseDatosDeClientes))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(BaseDatosDeClientes, FileMode.Open);
                BaseDatosClientes = (List<Cliente>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }


        public static void ImprimirClientes()
        {
            foreach (Cliente cliente in BaseDatosClientes)
            {
                cliente.ImprimirCliente();
            }
        }

        public static Cliente BuscarClientePorCedula(string parametro_cedula)
        {
            return BaseDatosClientes.FirstOrDefault(bdc => bdc.getCedula() == parametro_cedula);
        }

        public static void ListarClientes()
        {

            foreach (var cliente in BaseDatosClientes)
            {
                cliente.ImprimirCliente();
            }
        }

        public static Empleado BuscarEmpleadoPorCedula(string parametro_cedulaEmpleado)
        {
            return BaseDatosEmpleados.FirstOrDefault(bde => bde.getCedulaEmpleado() == parametro_cedulaEmpleado);
        }


        public static void ListarEmpleados()
        {
            foreach (Empleado empleado in BaseDatosEmpleados)
            {
                empleado.ImprimirEmpleado();
            }
        }

        public static Producto BuscarProductoPorCodigo(string parametro_codigoProducto)
        {
            return BaseDatosProductos.FirstOrDefault(bdp => bdp.getCodigoProducto() == parametro_codigoProducto);
        }

        public static void ListarProductos()
        {
            foreach (Producto producto in BaseDatosProductos)
            {
                producto.ImprimirProducto();
            }

        }


        public static Factura BuscarFacturaPorCedulaCliente(string parametro_cedulaCliente)
        {
            return BaseDatosFacturas.FirstOrDefault(bdf => bdf.getCedulaCliente() == parametro_cedulaCliente);
        }

        public static Factura BuscarFacturaPorNumero(string parametro_numeroFactura)
        {
            return BaseDatosFacturas.FirstOrDefault(bdf => bdf.getNumeroFactura() == parametro_numeroFactura);
        }


        public static void ListarFacturas()
        {
            foreach (Factura factura in BaseDatosFacturas)
            {
                factura.ImprimirFactura();
            }

        }

        public static Inventario BuscarInventarioPorCodigo(string parametro_codigoProducto)
        {
            return BaseDatosInventario.FirstOrDefault(bdi => bdi.GetCodigoProducto() == parametro_codigoProducto);
        }

        public static Inventario BuscarInventarioPorNombreProducto(string parametro_nombreProducto)
        {
            return BaseDatosInventario.FirstOrDefault(bdi => bdi.GetNombreProducto() == parametro_nombreProducto);
        }


        public static void ListarInventario()
        {
            foreach (Inventario inventario in BaseDatosInventario)
            {
                inventario.ImprimirInventario();
            }
        }

        public static Proveedor BuscarProveedorPorRuc(string parametro_rucProveedor)
        {
            return BaseDatosProveedor.FirstOrDefault(bdp => bdp.GetRuc() == parametro_rucProveedor);
        }

        public static Proveedor BuscarProveedorPorNombre(string parametro_nombreProveedor)
        {
            return BaseDatosProveedor.FirstOrDefault(bdp => bdp.GetNombre() == parametro_nombreProveedor);
        } 

        public static void ListarProveedores()
        {
            foreach (Proveedor proveedor in BaseDatosProveedor)
            {
                proveedor.ImprimirProveedor();
            }
        }


    }

}