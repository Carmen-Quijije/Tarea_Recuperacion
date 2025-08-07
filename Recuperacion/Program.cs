using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recuperacion.Base;
using Recuperacion.Clases;

namespace Recuperacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseDeDatos.cargarDatosDesdeArchivoCliente();
            BaseDeDatos.cargarDatosDesArchivoEmpleado();
            BaseDeDatos.cargarDatosDesdeArchivoProducto();
            BaseDeDatos.cargarDatosDesdeArchivoFactura();
            BaseDeDatos.cargarDatosDesdeArchivoInventario();
            BaseDeDatos.cargarDatosDesdeArchivoProveedor();


            while (true)
            {
                Menu();
            }
        }
        private static void Menu()
        {   
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("           SISTEMA GESTIÓN SUPERMERCADO ");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Gestión de Clientes");
            Console.WriteLine("2. Gestión de Empleados");
            Console.WriteLine("3. Gestión de Productos");
            Console.WriteLine("4. Gestion Inventario");
            Console.WriteLine("5. Gestión de Proveedor");
            Console.WriteLine("6. Gestión de Facturas");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Elije una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    MenuClientes();
                break;
                case "2":
                    MenuEmpleados();
                break;
                case "3":
                   MenuProductos();
                break;
                case "4":
                    MenuInventario();
                    break;
                case "5":
                    MenuProveedor();
                    break;
                case "6":
                    MenuFactura();
                    break;
                default:
                    Console.WriteLine("Opción no válida, intentar de nuevo.");
                    Console.ReadLine();
                    Console.Clear();
                    break;
                                      
            }
            Menu();


        }

        private static void MenuFactura()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("             GESTIÓN DE FACTURAS");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Crear Factura");
            Console.WriteLine("2. Buscar Factura");
            Console.WriteLine("3. Ver todas las Facturas");
            Console.WriteLine("4. Actualizar Factura");
            Console.WriteLine("5. Eliminar Factura");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearFactura();
                    BaseDeDatos.guardarDatosEnArchivoFactura();
                    break;
                case "2":
                    BuscarFactura();
                    break;
                case "3":
                    ListarFactura();
                    break;
                case "4":
                    ActualizarFactura();
                    BaseDeDatos.guardarDatosEnArchivoFactura();
                    break;
                case "5":
                    EliminarFactura();
                    BaseDeDatos.guardarDatosEnArchivoFactura();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;
            }
            Menu();


        }

        private static void EliminarFactura()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("            ELIMINAR FACTURA");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Número de la factura a eliminar: ");
            string numeroFactura = Console.ReadLine();
            Factura facturaEliminar = BaseDeDatos.BuscarFacturaPorNumero(numeroFactura);
            if (facturaEliminar != null)
            {
                Console.WriteLine("Factura encontrada:");
                Console.WriteLine("----------------------------------------");
                facturaEliminar.ImprimirFactura();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar esta factura? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosFacturas.Remove(facturaEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Factura eliminada exitosamente.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Factura no encontrada.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuFactura();
        }


        private static void ActualizarFactura()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           ACTUALIZAR FACTURA");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Número de la factura a actualizar: ");
            string numeroFactura = Console.ReadLine();
            Factura facturaActualizar = BaseDeDatos.BuscarFacturaPorNumero(numeroFactura);
            if (facturaActualizar != null)
            {
                Console.WriteLine("Ingrese los nuevos datos (deje en blanco para no modificar):");
                Console.WriteLine("---------------------------------------------");

                Console.Write("Nueva cédula del cliente: ");
                string nuevaCedulaCliente = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaCedulaCliente))
                    facturaActualizar.ActualizarCedulaCliente(nuevaCedulaCliente);

                Console.Write("Nuevo nombre del cliente: ");
                string nuevoNombreCliente = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoNombreCliente))
                    facturaActualizar.ActualizarNombreCliente(nuevoNombreCliente);

                Console.Write("Nuevo subtotal: ");
                string nuevoSubtotal = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoSubtotal) && decimal.TryParse(nuevoSubtotal, out decimal subtotal))
                    facturaActualizar.ActualizarSubtotal(subtotal);

                Console.Write("Nuevo porcentaje de IVA: ");
                string nuevoPorcentajeIva = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoPorcentajeIva) && decimal.TryParse(nuevoPorcentajeIva, out decimal porcentajeIva))
                    facturaActualizar.ActualizarPorcentajeIva(porcentajeIva);
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Factura actualizada exitosamente.");
            }
            else
            {
                Console.WriteLine("Factura no encontrada.");
            }

            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuFactura();
        }
                              


        private static void ListarFactura()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             LISTA DE FACTURAS");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            BaseDeDatos.ListarFacturas();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuFactura();

        }

        private static void BuscarFactura()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             BUSCAR FACTURA");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Cédula del Cliente: ");
            string cedulaCliente = Console.ReadLine();
            Console.WriteLine();
            Factura objFacturaBuscada = BaseDeDatos.BuscarFacturaPorCedulaCliente(cedulaCliente);
            if (objFacturaBuscada == null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos de la Factura Encontrada");
                Console.WriteLine("---------------------------------------------");
                objFacturaBuscada.ImprimirFactura();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Factura no encontrada.!!");
            }

            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuFactura();
        }
        
               

        private static void CrearFactura()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("              CREAR FACTURA");
            Console.WriteLine("---------------------------------------------");            
            Console.Write("Cédula del cliente: ");
            string cedulaCliente = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombre del Cliente: ");
            string nombreCliente = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Fecha de emisión (yyyy-MM-dd): ");
            DateTime fechaEmision = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Subtotal: ");
            decimal subtotal = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Porcentaje IVA: ");
            decimal porcentajeIva = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Está pagada la factura? (Si/No): ");
            string estadoFacturaInput = Console.ReadLine().Trim().ToLower();
            bool estadoFactura = (estadoFacturaInput == "si" || estadoFacturaInput == "sí");
            Console.WriteLine("----------------------------------------------");
            Factura objFactura = new Factura(0, "0001", cedulaCliente, nombreCliente, fechaEmision, estadoFactura, subtotal, porcentajeIva, 0, 0, 0, "Pendiente");
            Console.WriteLine("Factura creada con éxito.!!");
            Console.ReadLine();
            Console.WriteLine("Presione enter para continuar...");

            MenuFactura();


        }

        
        private static void MenuProveedor()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("             GESTIÓN DE PROVEEDORES");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Agregar Proveedor");
            Console.WriteLine("2. Buscar Proveedor");
            Console.WriteLine("3. Ver todos los Proveedores");
            Console.WriteLine("4. Actualizar Proveedor");
            Console.WriteLine("5. Eliminar Proveedor");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "2":
                    BuscarProveedor();
                    break;
                case "3":
                    ListarProveedor();
                    break;
                case "4":
                    ActualizarProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "5":
                    EliminarProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;
            }

        }

        private static void EliminarProveedor()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("            ELIMINAR PROVEEDOR");
            Console.WriteLine("---------------------------------------------");
            Console.Write("RUC del proveedor a eliminar: ");
            string rucProveedor = Console.ReadLine();
            Proveedor proveedorEliminar = BaseDeDatos.BuscarProveedorPorRuc(rucProveedor);
            if (proveedorEliminar != null)
            {
                Console.WriteLine("Proveedor encontrado:");
                Console.WriteLine("----------------------------------------");
                proveedorEliminar.ImprimirProveedor();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar este proveedor? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosProveedor.Remove(proveedorEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Proveedor eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Proveedor no encontrado.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();


            MenuProveedor();

        }

        public static void ActualizarProveedor()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           ACTUALIZAR PROVEEDOR");
            Console.WriteLine("---------------------------------------------");
            Console.Write("RUC del proveedor a actualizar: ");
            string rucProveedor = Console.ReadLine();
            Proveedor proveedorActualizar = BaseDeDatos.BuscarProveedorPorRuc(rucProveedor);
            if (proveedorActualizar != null)
            {
                Console.WriteLine("Proveedor encontrado:");
                proveedorActualizar.ImprimirProveedor();
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Ingrese los nuevos datos (deje en blanco para no modificar):");
                Console.WriteLine("---------------------------------------------");
                Console.Write("Nuevo RUC del proveedor: ");
                string nuevoRuc = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoRuc))
                    proveedorActualizar.ActualizarRuc(nuevoRuc);

                Console.Write("Nuevo nombre del proveedor: ");
                string nuevoNombre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoNombre))
                    proveedorActualizar.ActualizarNombre(nuevoNombre);

                Console.Write("Nuevo teléfono del proveedor: ");
                string nuevoTelefono = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoTelefono))
                    proveedorActualizar.ActualizarTelefono(nuevoTelefono);

                Console.Write("Nueva dirección del proveedor: ");
                string nuevaDireccion = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaDireccion))
                    proveedorActualizar.ActualizarDireccion(nuevaDireccion);

                Console.Write("Nuevo email del proveedor: ");
                string nuevoEmail = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoEmail))
                    proveedorActualizar.ActualizarEmail(nuevoEmail);

                Console.Write("Nueva fecha de registro (yyyy-MM-dd): ");
                string nuevaFechaInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaFechaInput) && DateTime.TryParse(nuevaFechaInput, out DateTime nuevaFecha))
                    proveedorActualizar.ActualizarFechaRegistro(nuevaFecha);

                Console.Write("¿Está activo el proveedor? (Si/No): ");
                string activoInput = Console.ReadLine().Trim().ToLower();
                bool activo = (activoInput == "si" || activoInput == "sí");
                if (activoInput == "si" || activoInput == "sí")
                    proveedorActualizar.ActualizarActivo(true);
                else if (activoInput == "no" || activoInput == "no")
                    proveedorActualizar.ActualizarActivo(false);

                Console.Write("Nueva cantidad de pedidos: ");
                string nuevaCantidadPedidosInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaCantidadPedidosInput) && int.TryParse(nuevaCantidadPedidosInput, out int nuevaCantidadPedidos))
                    proveedorActualizar.ActualizarCantidadPedidos(nuevaCantidadPedidos);

                Console.Write("Nuevo total de compras: ");
                string nuevoTotalComprasInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoTotalComprasInput) && decimal.TryParse(nuevoTotalComprasInput, out decimal nuevoTotalCompras))
                    proveedorActualizar.ActualizarTotalCompras(nuevoTotalCompras);

                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Proveedor actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Proveedor no encontrado.");
            }

            MenuProveedor();
        }
                             



        private static void ListarProveedor()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             LISTA DE PROVEEDORES");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            BaseDeDatos.ListarProveedores();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuProveedor();

        }

        private static void BuscarProveedor()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             BUSCAR PROVEEDOR");
            Console.WriteLine("---------------------------------------------");
            Console.Write("RUC del proveedor a buscar: ");
            string rucProveedor = Console.ReadLine();
            Proveedor objProveedorBuscado = BaseDeDatos.BuscarProveedorPorRuc(rucProveedor);
            if (objProveedorBuscado != null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos del Proveedor Encontrado");
                Console.WriteLine("---------------------------------------------");
                objProveedorBuscado.ImprimirProveedor();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Proveedor no encontrado.!!");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuProveedor();

        }

        private static void CrearProveedor()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("         CREAR NUEVO PROVEEDOR");
            Console.WriteLine("---------------------------------------------");
            Console.Write("RUC: ");
            string ruc = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Fecha de Registro (yyyy-MM-dd): ");
            DateTime fechaRegistro = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Está activo el proveedor? (Si/No): ");
            string activoInput = Console.ReadLine().Trim().ToLower();
            bool activo = (activoInput == "si" || activoInput == "sí");
            Console.WriteLine();
            Console.Write("Cantidad de Pedidos: ");
            int cantidadPedidos = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Total Compras: ");
            decimal totalCompras = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("----------------------------------------------");
            Proveedor objProveedor = new Proveedor(0, ruc, nombre, direccion, telefono, email, fechaRegistro, activo, cantidadPedidos, totalCompras);
            Console.WriteLine("Proveedor creado con éxito.!!");
            Console.ReadLine();
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuProveedor();


        }

        private static void MenuInventario()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("             GESTIÓN DE INVENTARIO");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Agregar Producto al Inventario");
            Console.WriteLine("2. Buscar Producto en el Inventario");
            Console.WriteLine("3. Ver todos los Productos en el Inventario");
            Console.WriteLine("4. Actualizar Producto en el Inventario");
            Console.WriteLine("5. Eliminar Producto del Inventario");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearInventario();
                    BaseDeDatos.guardarDatosEnArchivoInventario();
                    break;
                case "2":
                    BuscarInventario();
                    break;
                case "3":
                    ListarInventario();
                    break;
                case "4":
                    ActualizarInventario();
                    BaseDeDatos.guardarDatosEnArchivoInventario();
                    break;
                case "5":
                    EliminarInventario();
                    BaseDeDatos.guardarDatosEnArchivoInventario();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;
            }
            Menu();

        }

        private static void ActualizarInventario()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("     ACTUALIZAR PRODUCTO DEL INVENTARIO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a actualizar: ");
            string codigoProducto = Console.ReadLine();
            Inventario inventarioActualizar = BaseDeDatos.BuscarInventarioPorCodigo(codigoProducto);

            if (inventarioActualizar != null)
            {
                Console.WriteLine("Producto encontrado:");
                Console.WriteLine("----------------------------------------");
                inventarioActualizar.ImprimirInventario();
                Console.WriteLine("----------------------------------------");

                Console.Write("Nuevo código del producto (dejar vacío para no cambiar): ");
                string nuevoCodigo = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoCodigo))
                {
                    string resultado = inventarioActualizar.ActualizarCodigoProducto(nuevoCodigo);
                    Console.WriteLine(resultado);
                }

                Console.Write("Nuevo nombre del producto (dejar vacío para no cambiar): ");
                string nuevoNombre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    string resultado = inventarioActualizar.ActualizarNombreProducto(nuevoNombre);
                    Console.WriteLine(resultado);
                }

                Console.Write("Nueva cantidad actual (dejar vacío para no cambiar): ");
                string nuevaCantidadInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaCantidadInput))
                {
                    if (int.TryParse(nuevaCantidadInput, out int nuevaCantidad))
                    {
                        inventarioActualizar.ActualizarCantidad(nuevaCantidad);
                    }
                    else
                    {
                        Console.WriteLine("Cantidad no válida. No se realizaron cambios en la cantidad.");
                    }
                }

                Console.Write("Nueva fecha de último ingreso (yyyy-MM-dd, dejar vacío para no cambiar): ");
                string nuevaFechaInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaFechaInput))
                {
                    if (DateTime.TryParse(nuevaFechaInput, out DateTime nuevaFecha))
                    {
                        inventarioActualizar.ActualizarFechaUltimoIngreso(nuevaFecha);
                    }
                    else
                    {
                        Console.WriteLine("Fecha no válida. No se realizaron cambios.");
                    }
                }
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Producto actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Producto no encontrado en el inventario.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuInventario();
        }
    



        private static void EliminarInventario()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("         ELIMINAR PRODUCTO DEL INVENTARIO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a eliminar: ");
            string codigoProducto = Console.ReadLine();
            Inventario inventarioEliminar = BaseDeDatos.BuscarInventarioPorCodigo(codigoProducto);
            if (inventarioEliminar != null)
            {
                Console.WriteLine("Producto encontrado:");
                Console.WriteLine("----------------------------------------");
                inventarioEliminar.ImprimirInventario();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar este producto del inventario? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosInventario.Remove(inventarioEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Producto eliminado del inventario exitosamente.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Producto no encontrado en el inventario.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuInventario();

        }
                               

        private static void ListarInventario()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("      LISTA DE PRODUTOS EN INVENTARIO");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            BaseDeDatos.ListarInventario();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuInventario();

        }

        private static void BuscarInventario()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("   BUSCAR INVENTARIO PRODUCTOS REALIZADOS");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a buscar: ");
            string codigoProducto = Console.ReadLine();
            Inventario objInventarioBuscado = BaseDeDatos.BuscarInventarioPorCodigo(codigoProducto);
            if (objInventarioBuscado != null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos del Inventario Encontrado");
                Console.WriteLine("---------------------------------------------");
                objInventarioBuscado.ImprimirInventario();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Inventario no encontrado.!!");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuInventario();

        }

        
        private static void CrearInventario()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("         GENERAR INVENTARIO PRODUCTO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto: ");
            string codigoProducto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombre del producto: ");
            string nombreProducto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Cantidad Actual: ");
            int cantidadActual = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Cantidad Mínima: ");
            int cantidadMinima = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Cantidad Máxima: ");
            int cantidadMaxima = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Fecha Último Ingreso (yyyy-MM-dd): ");
            DateTime fechaUltimoIngreso = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Está vencido el producto? (Si/No): ");
            string productoVencidoInput = Console.ReadLine().Trim().ToLower();
            bool productoVencido = (productoVencidoInput == "si" || productoVencidoInput == "sí");
            Console.WriteLine("----------------------------------------------");
            Inventario objInventario = new Inventario(codigoProducto, nombreProducto, cantidadActual, cantidadMinima, cantidadMaxima, fechaUltimoIngreso, productoVencido);
            Console.WriteLine("Inventario generado con éxito.!!");
            Console.ReadLine();
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuInventario();


        }

        private static void MenuProductos()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("             GESTIÓN PRODUCTOS");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Agregar Producto");
            Console.WriteLine("2. Buscar Producto");
            Console.WriteLine("3. Ver todos los Productos");
            Console.WriteLine("4. Actualizar Producto");
            Console.WriteLine("5. Eliminar Producto");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearProducto();
                    BaseDeDatos.guardarDatosEnArchivoProducto();
                    break;
                case "2":
                    BuscarProducto();
                    break;
                case "3":
                    ListarProducto();
                    break;
                case "4":
                    ActualizarProducto();
                    BaseDeDatos.guardarDatosEnArchivoProducto();
                    break;
                case "5":
                    EliminarProducto();
                    BaseDeDatos.guardarDatosEnArchivoProducto();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;

            }
            Menu();

        }

        private static void EliminarProducto()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("            ELIMINAR PRODUCTO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a eliminar: ");
            string codigoProducto = Console.ReadLine();
            Producto productoEliminar = BaseDeDatos.BuscarProductoPorCodigo(codigoProducto);
            if (productoEliminar != null)
            {
                Console.WriteLine("Producto encontrado:");
                Console.WriteLine("----------------------------------------");
                productoEliminar.ImprimirProducto();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar este producto? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosProductos.Remove(productoEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Producto eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Producto no encontrado.");
            }

            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuProductos();



        }

        private static void ActualizarProducto()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           ACTUALIZAR PRODUCTO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a actualizar: ");
            string codigoProducto = Console.ReadLine();
            Producto productoActualizar = BaseDeDatos.BuscarProductoPorCodigo(codigoProducto);
            if (productoActualizar != null)
            {
                Console.WriteLine("Producto encontrado:");
                productoActualizar.ImprimirProducto();
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Ingrese los nuevos datos (deje en blanco para no modificar):");
                Console.WriteLine("---------------------------------------------");
                Console.Write("Nueva fecha de ingreso (yyyy-MM-dd): ");
                string nuevaFechaIngreso = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaFechaIngreso) && DateTime.TryParse(nuevaFechaIngreso, out DateTime fechaIngreso))
                    productoActualizar.ActualizarFechaIngreso(fechaIngreso);
                
                Console.Write("Nuevo precio unitario: ");
                string nuevoPrecioUnitario = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoPrecioUnitario) && decimal.TryParse(nuevoPrecioUnitario, out decimal precioUnitario))
                    productoActualizar.actualizarPrecioUnitario(precioUnitario);
                
                Console.Write("Nueva cantidad disponible: ");
                string nuevaCantidadDisponible = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevaCantidadDisponible) && int.TryParse(nuevaCantidadDisponible, out int cantidadDisponible))
                    productoActualizar.actualizarCantidad(cantidadDisponible);
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Producto actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }

            MenuProductos();


        }

        private static void ListarProducto()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             LISTA DE PRODUCTOS");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            BaseDeDatos.ListarProductos();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();


            MenuProductos();


        }

        private static void BuscarProducto()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             BUSCAR PRODUCTO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto a buscar: ");
            string codigoProducto = Console.ReadLine();
            Producto objProductoBuscado = BaseDeDatos.BuscarProductoPorCodigo(codigoProducto);
            if (objProductoBuscado != null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos del Producto Encontrado");
                Console.WriteLine("---------------------------------------------");
                objProductoBuscado.ImprimirProducto();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Producto no encontrado.!!");
            }

            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuProductos();


        }

        private static void CrearProducto()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("              CREAR PRODUCTO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Código del producto: ");
            string codigoProducto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombre del producto: ");
            string nombreProducto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Descripción del producto: ");
            string descripcionProducto = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Fecha de Ingreso (yyyy-MM-dd): ");
            DateTime fechaIngreso = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Precio Unitario: ");
            decimal precioUnitario = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Cantidad Disponible: ");
            int cantidadDisponible = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Está disponible el producto? (Si/No): ");
            string estadoProductoInput = Console.ReadLine().Trim().ToLower();
            bool estadoProducto = (estadoProductoInput == "si" || estadoProductoInput == "sí");
            Console.WriteLine("----------------------------------------------");

            Producto objProducto = new Producto(0, codigoProducto, nombreProducto, descripcionProducto, fechaIngreso, precioUnitario, cantidadDisponible, estadoProducto);
            Console.WriteLine("Producto creado con éxito.!!");
            Console.ReadLine();


            MenuProductos();

        }



        private static void MenuEmpleados()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("           GESTIÓN DE EMPLEADOS");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Agregar Empleado");
            Console.WriteLine("2. Buscar Empleado");
            Console.WriteLine("3. Ver todos los Empleados");
            Console.WriteLine("4. Actualizar Empleado");
            Console.WriteLine("5. Eliminar Empleado");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearEmpleado();
                    BaseDeDatos.guardarDatosEnArchivoEmpleado();
                    break;
                case "2":
                    BuscarEmpleado();
                    break;
                case "3":
                    ListarEmpleados();
                    break;
                case "4":
                    ActualizarEmpleado();
                    BaseDeDatos.guardarDatosEnArchivoEmpleado();
                    break;
                case "5":
                    EliminarEmpleado();
                    BaseDeDatos.guardarDatosEnArchivoEmpleado();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;

            }
            Menu();

        }

        private static void EliminarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("            ELIMINAR EMPLEADO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del empleado a eliminar: ");
            string cedulaEmpledo = Console.ReadLine();
            Empleado empleadoEliminar = BaseDeDatos.BuscarEmpleadoPorCedula(cedulaEmpledo);
            if (empleadoEliminar != null)
            {
                Console.WriteLine("Empleado encontrado:");
                Console.WriteLine("----------------------------------------");
                empleadoEliminar.ImprimirEmpleado();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar este empleado? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosEmpleados.Remove(empleadoEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Empleado eliminado exitosamente!!.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Empleado no encontrado.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuEmpleados();
        }


        private static void ActualizarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           ACTUALIZAR EMPLEADO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del empleado a actualizar: ");
            string cedulaEmpledo = Console.ReadLine();
            Empleado empleadoActualizar = BaseDeDatos.BuscarEmpleadoPorCedula(cedulaEmpledo);
            if (empleadoActualizar != null)
            {
                Console.WriteLine("Empleado encontrado:");
                empleadoActualizar.ImprimirEmpleado();
                Console.WriteLine("Ingrese los nuevos datos (deje en blanco para no modificar):");
                Console.WriteLine("---------------------------------------------");

                // Cargo
                Console.Write("Ingrese Nuevo cargo: ");
                string nuevoCargo = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoCargo))
                    empleadoActualizar.ActualizarCargo(nuevoCargo);

                // Salario
                Console.Write("Ingrese Nuevo salario: ");
                string nuevoSalario = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoSalario) && decimal.TryParse(nuevoSalario, out decimal salario))
                    empleadoActualizar.ActualizarSalario((int)salario);

                // Horas Extra
                Console.Write("Nuevas horas extra: ");
                string nuevasHorasExtra = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevasHorasExtra) && int.TryParse(nuevasHorasExtra, out int horasExtra))
                    empleadoActualizar.ActualizarHorasExtra(horasExtra);

                // Estado
                Console.Write("¿Está activo el empleado? (Si/No): ");
                string estadoEmpleadoInput = Console.ReadLine().Trim().ToLower();
                bool nuevoEstado = estadoEmpleadoInput == "Si";
                empleadoActualizar.ActualizarEstadoEmpleado(nuevoEstado);

                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Empleado actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Empleado no encontrado.");
            }

            MenuEmpleados();

        }


        private static void ListarEmpleados()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             LISTA DE EMPLEADOS");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            BaseDeDatos.ListarEmpleados();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuEmpleados();
        }

        private static void BuscarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             BUSCAR EMPLEADO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del empleado a buscar: ");
            string cedulaEmpleado = Console.ReadLine();
            Empleado objEmpleadoBuscado = BaseDeDatos.BuscarEmpleadoPorCedula(cedulaEmpleado);
            if (objEmpleadoBuscado != null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos del Empleado Encontrado");
                Console.WriteLine("---------------------------------------------");
                objEmpleadoBuscado.ImprimirEmpleado();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Empleado no encontrado.!!");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();


            MenuEmpleados();
        }

        private static void CrearEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("              CREAR EMPLEADO");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del empleado: ");
            string cedulaEmpleado = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombres del empleado: ");
            string nombresEmpleado = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Apellidos del empleado: ");
            string apellidosEmpleado = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Cargo del empleado: ");
            string cargo = Console.ReadLine();
            Console.WriteLine();            
            Console.Write("Fecha de Contratación (yyyy-MM-dd): ");
            DateTime fechaContratacion = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Salario del empleado: ");
            decimal salario = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Horas Extra trabajadas: ");
            int horasExtra = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Está activo el empleado? (Si/No): ");
            string estadoEmpleadoInput = Console.ReadLine().Trim().ToLower();
            bool estadoEmpleado = (estadoEmpleadoInput == "si");
            Console.WriteLine("----------------------------------------------");

            Empleado objEmpleado = new Empleado(0, cedulaEmpleado, nombresEmpleado, apellidosEmpleado, cargo, fechaContratacion, salario, horasExtra, estadoEmpleado);
            Console.WriteLine("Empleado creado con exito.!!");
            Console.ReadLine();


            MenuEmpleados();
        }




        private static void MenuClientes()
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("           GESTIÓN DE CLIENTES");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Agregar Cliente");
            Console.WriteLine("2. Buscar Cliente");
            Console.WriteLine("3. Ver todos los Clientes");
            Console.WriteLine("4. Actualizar Cliente");
            Console.WriteLine("5. Eliminar Cliente");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine("-----------------------------------------------------");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    CrearCliente();
                    BaseDeDatos.guardarDatosEnArchivoCliente();
                    break;
                case "2":
                    BuscarCliente();
                    break;
                case "3":
                    ListarCliente();
                    break;
                case "4":
                    ActualizarCliente();
                    BaseDeDatos.guardarDatosEnArchivoCliente();
                    break;                
                case "5":
                    EliminarCliente();
                    BaseDeDatos.guardarDatosEnArchivoCliente();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Console.ReadLine();
                    break;

            }
            Menu();



        }

        private static void EliminarCliente()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("            ELIMINAR CLIENTE");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del cliente a eliminar: ");
            string cedulaEmpleado = Console.ReadLine();
            Cliente clienteEliminar = BaseDeDatos.BuscarClientePorCedula(cedulaEmpleado);

            if (clienteEliminar != null)
            {
                Console.WriteLine("Cliente encontrado:");
                Console.WriteLine("----------------------------------------");
                clienteEliminar.ImprimirCliente();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.Write("¿Está seguro de eliminar este cliente? (Si/No): ");
                string respuesta = Console.ReadLine().Trim().ToLower();
                if (respuesta == "si" || respuesta == "sí")
                {
                    BaseDeDatos.BaseDatosClientes.Remove(clienteEliminar);
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Cliente eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("Operación cancelada.");
                }
            }
            else
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Cliente no encontrado.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuClientes();
        }


        private static void ActualizarCliente()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           ACTUALIZAR CLIENTE");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del cliente a actualizar: ");
            string cedulaCliente = Console.ReadLine();
            Cliente clienteActualizar = BaseDeDatos.BuscarClientePorCedula(cedulaCliente);

            if (clienteActualizar != null)
            {
                Console.WriteLine("Cliente encontrado:");
                clienteActualizar.ImprimirCliente();

                Console.WriteLine("Ingrese los nuevos datos (deje en blanco para no modificar):");
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine();
                Console.Write("Nuevas compras realizadas: ");
                string nuevasCompras = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevasCompras) && int.TryParse(nuevasCompras, out int comprasRealizadas))
                    clienteActualizar.ActualizarComprasRealizadas(comprasRealizadas);

                Console.Write("Nuevo monto total de compras: ");
                string nuevoMonto = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoMonto) && int.TryParse(nuevoMonto, out int montoTotal))
                    clienteActualizar.ActualizarMontoCompras(montoTotal);

                Console.WriteLine("---------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("Cliente actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Cliente no encontrado.");
            }
            Console.WriteLine("Presione enter para continuar...");
            Console.ReadLine();

            MenuClientes();
        }

        private static void ListarCliente()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             LISTA DE CLIENTES");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            Base.BaseDeDatos.ListarClientes();
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presiona enter para retroceder...");
            Console.ReadLine();

            MenuClientes();

        }


        private static void BuscarCliente()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             BUSCAR CLIENTE");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine();
            Console.Write("Cédula del cliente a buscar: ");
            string cedulaCliente = Console.ReadLine();
            Cliente objClienteBuscado = BaseDeDatos.BuscarClientePorCedula(cedulaCliente);

            if (objClienteBuscado != null)
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Datos del Cliente Encontrado");
                Console.WriteLine("---------------------------------------------");

                objClienteBuscado.ImprimirCliente();
            }
            else
            {
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Cliente no encontrado.!!");
            }
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Presiona enter para retroceder...");
            Console.ReadLine();


            MenuClientes();
            
        }

       
        private static void CrearCliente()
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("              CREAR CLIENTES");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Cédula del cliente: ");
            string cedulaCliente = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nombres del cliente: ");
            string nombresCliente = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Apellidos del cliente: ");
            string apellidosCliente = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Ingrese Fecha de Nacimiento (yyyy-MM-dd): ");
            DateTime fechaNacimiento = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Correo Electrónico: ");
            string correo = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Compras Realizadas: ");
            int comprasRealizadas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Monto Total de Compras: ");
            int montoTotalCompras = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("¿Es Miembro del Club Más? (Si/No): ");
            string miembroClubMasInput = Console.ReadLine().Trim().ToLower();
            bool miembroClubMas = (miembroClubMasInput == "si" || miembroClubMasInput == "sí");
            Console.WriteLine("----------------------------------------------");

            Cliente objcliente = new Cliente (0, cedulaCliente, nombresCliente, apellidosCliente, fechaNacimiento, correo, comprasRealizadas, montoTotalCompras, miembroClubMas);
            Console.WriteLine("Cliente creado con exito.!!");
            Console.ReadLine();


            MenuClientes();
        }

    }
}
