# Bitacora

## 22/11/2026 12:36 PM

Se definieron las 6 reglas de negocio del caso Renta de vehiculos: duracion de 1 a 30 dias, deposito del 40 %, estados del vehiculo, documentos vigentes del cliente, recargo del 20 % por dia de retraso y devolucion del deposito con descuento del recargo. Si el recargo es mayor que el deposito, el cliente paga lo que resta.

## 22/11/2026 12:57 PM

Se diseño la base de datos RentaVehiculosDB con 5 tablas: Usuarios, Vehiculos, Clientes, Reservas y Depositos. Los vehiculos son de dos tipos, auto deportivo y jeepeta, y cada uno tiene un dato propio: el auto deportivo se identifica por sus caballos de fuerza y la jeepeta por si es 4x4.

## 22/11/2026 03:16 PM

Se reviso el flujo completo y se ajusto el diseño: se agrego la tabla Pagos para el pago del alquiler y del recargo, el estado de la reserva (Activa, Devuelta, Cancelada), la cancelacion y edicion de reservas, la edicion de vehiculos y clientes con recalculo de las reservas activas, y la validacion de documentos vencidos.

## 22/11/2026 03:16 PM

Se revisaron las validaciones del sistema: se definio que excepcion se lanza en cada caso (reglas de negocio, datos invalidos, formato, base de datos) y se agregaron restricciones en la base de datos como segunda barrera. Las reglas pasaron a ser 10. Se decidio no incluir borrar clientes.

## 22/11/2026 03:16 PM

Se ajustaron las validaciones: la cedula debe tener 11 digitos y la licencia una letra seguida de 9 digitos. Se agrego la eliminacion de vehiculos sin perder el historial, porque el vehiculo queda inactivo, y el registro de los dias de retraso en cada devolucion tardia.

## 22/11/2026 03:18 PM

Se creo la capa Datos (solucion RentaVehiculos.Datos) con la carpeta Modelos: el enum EstadoVehiculo con los estados Disponible, Rentado y Mantenimiento, el enum EstadoReserva con Activa, Devuelta y Cancelada, y la excepcion propia ReglaNegocioException, que guarda el numero de la regla de negocio que se rompio.

## 22/11/2026 03:45 PM

Se crearon las clases de los vehiculos: la clase abstracta Vehiculo, con propiedades validadas para la placa y el precio por dia, y sus dos clases hijas AutoDeportivo (con caballos de fuerza) y Jeepeta (con 4x4), cada una con su propia descripcion.

## 22/11/2026 04:21 PM

Se crearon las clases Cliente, con validacion de la cedula (11 digitos) y de la licencia (una letra y 9 digitos), y Reserva, que valida los dias de 1 a 30 y se ordena por fecha de inicio con IComparable.

## 22/11/2026 04:29 PM

Se redacto el planteamiento del problema en el README: la empresa dominicana de renta de vehiculos que hoy lleva su flota y sus reservas en cuaderno o en Excel, los errores que eso causa y como el sistema los evita.

## 22/11/2026 04:45 PM

Se creo la interfaz IReservable en la capa Datos, con el metodo PuedeReservarse, y la clase abstracta Vehiculo la implementa: un vehiculo puede reservarse solo si esta activo y su estado es Disponible.

## 22/11/2026 05:01 PM

Se creo el record Deposito en la capa Datos, con el id del deposito, el id de la reserva, el monto, la fecha del deposito y el monto devuelto, que puede estar vacio hasta que se devuelva el vehiculo. Se uso un record porque un deposito solo guarda datos y no cambia despues de crearse. Un record es inmutable y compara por sus valores, y tiene menos codigo que una clase. No lleva validaciones porque se haran en la capa Negocio.

## 22/11/2026 06:05 PM

Se crearon el enum ConceptoPago, con los conceptos Alquiler y Recargo, y la clase Pago en la capa Datos. La clase Pago valida que el monto sea mayor que 0 y lanza una excepcion si no lo es.

## 22/11/2026 06:23 PM

Se creo el atributo propio ColumnaAtributo en la capa Datos, con un titulo y un orden, y se aplico a las propiedades Placa, Marca, Modelo, PrecioPorDia y Estado de Vehiculo. Se hizo para leer esos datos con reflection mas adelante y armar los reportes sin escribir las columnas a mano.

## 22/11/2026 06:42 PM

Se creo la clase Flota en la capa Datos, que implementa IEnumerable de Vehiculo para poder recorrer los vehiculos con foreach. Tiene un metodo Agregar que no acepta vehiculos nulos.

## 22/11/2026 06:47 PM

Se agrego el paquete Microsoft.Data.SqlClient a la capa Datos y se creo la clase ConexionBD en la carpeta ConexionesCambiosDB, con la cadena de conexion a RentaVehiculosDB.

## 05/12/2026 07:57 PM

Se creo la clase VehiculoDatos en la carpeta ConexionesCambiosDB de la capa Datos, con su primer metodo ObtenerTodos, que lee los vehiculos activos de la base de datos.

## 05/12/2026 08:10 PM

Se agrego el metodo ObtenerPorId a la clase VehiculoDatos, que busca un vehiculo por su id usando un parametro SQL. No filtra por Activo, para poder encontrar vehiculos inactivos desde reservas antiguas.

## 05/12/2026 08:53 PM

Se renombraron los metodos de VehiculoDatos a ObtenerVehiculos y ObtenerVehiculoPorId, y se agrego el metodo AgregarVehiculo, que guarda el vehiculo y le asigna el id generado.

## 06/12/2026 06:04 PM

Se agrego el metodo EditarVehiculo a la clase VehiculoDatos, que actualiza la placa, la marca, el modelo, el precio por dia, el estado y los datos propios del tipo (caballos de fuerza o 4x4) de un vehiculo existente. No modifica el tipo ni el estado activo del vehiculo.

## 06/12/2026 06:19 PM

Se agrego el metodo InactivarVehiculo a la clase VehiculoDatos, que marca el vehiculo como inactivo sin borrar la fila, para conservar el historial de reservas. Con esto queda completa la clase VehiculoDatos.

## 06/12/2026 06:35 PM

Se decidio que los clientes se inactiven en vez de eliminarse, para conservar el historial. Se agrego la columna Activo a la tabla Clientes en el script SQL y la propiedad Activo a la clase Cliente. Tambien se agrego la regla 11 al README: un cliente solo se puede inactivar si no tiene una reserva Activa, y un cliente inactivo no puede hacer reservas.

## 06/12/2026 06:43 PM

Se creo la clase ClienteDatos en la carpeta ConexionesCambiosDB de la capa Datos, con su primer metodo ObtenerClientes, que lee solo los clientes activos de la base de datos.

## 07/12/2026 09:16 PM

Se agrego el metodo ObtenerClientePorId a la clase ClienteDatos, que busca un cliente por su id usando un parametro SQL. No filtra por Activo, para conservar el historial y poder encontrar clientes inactivos desde reservas antiguas.

## 07/12/2026 09:25 PM

Se agrego el metodo AgregarCliente a la clase ClienteDatos, que guarda el cliente y le asigna el id generado. Las validaciones de documentos vencidos y duplicados quedan para la capa Negocio.

## 07/12/2026 10:31 PM

Se agregaron los metodos EditarCliente, InactivarCliente y ReactivarCliente a la clase ClienteDatos. EditarCliente no modifica la columna Activo, que solo cambia al inactivar o reactivar. Con esto queda completa la clase ClienteDatos. Tambien se actualizo la regla 11 del README para incluir la reactivacion.

## 08/12/2026 08:23 PM

Se creo la clase ReservaDatos en la carpeta ConexionesCambiosDB de la capa Datos, con sus dos primeros metodos, ObtenerReservas y ObtenerReservaPorId, que leen todas las reservas sin filtrar por estado para conservar el historial.

## 08/12/2026 08:34 PM

Se agregaron a la clase ReservaDatos los metodos AgregarReserva, EditarReserva, CancelarReserva y RegistrarDevolucion, todos con transaccion (BeginTransaction, Commit y Rollback) porque cada uno modifica varias tablas a la vez.

## 08/12/2026 08:52 PM

Se agrego el metodo CambiarPrecioVehiculo a la clase ReservaDatos, que cambia el precio del vehiculo y recalcula el total y el deposito de sus reservas activas en una transaccion. Tambien se crearon las clases DepositoDatos, PagoDatos y UsuarioDatos, con una consulta cada una.

## 08/12/2026 09:06 PM

Se agregaron el metodo ExistePlaca a la clase VehiculoDatos y los metodos ExisteCedula y ExisteLicencia a la clase ClienteDatos. Cuentan tambien los registros inactivos y usan un id excluido para poder editar un registro sin que choque consigo mismo. Con esto queda completa la capa Datos.

## 08/12/2026 09:10 PM

La capa Datos quedo completa, con ConexionBD y las clases VehiculoDatos, ClienteDatos, ReservaDatos, DepositoDatos, PagoDatos y UsuarioDatos. Se creo la solucion RentaVehiculos.Negocio con su proyecto de biblioteca de clases y su referencia a la capa Datos.

## 08/12/2026 09:16 PM

Se crearon las clases ReglasNegocio y VehiculoServicio en la capa Negocio, con los metodos ObtenerFlota, AgregarVehiculo, EditarVehiculo, CambiarEstadoVehiculo e InactivarVehiculo, que aplican la regla 9. Se decidio que un vehiculo inactivo no se puede editar y se actualizo la regla 9 del README. Tambien se corrigio EditarVehiculo para que guarde primero los demas datos y despues cambie el precio, y asi un error al guardar no deje el precio, los totales y los depositos cambiados a medias.

## 08/12/2026 09:29 PM

Se unieron las capas en una sola solucion, RentaVehiculos.slnx, con los proyectos RentaVehiculos.Datos y RentaVehiculos.Negocio. Se eliminaron las dos soluciones separadas, RentaVehiculos.Datos.slnx y RentaVehiculos.Negocio.slnx. Las referencias entre capas no cambiaron: Negocio sigue referenciando a Datos y Datos no referencia a Negocio.

## 08/12/2026 09:32 PM

Se creo la clase ClienteServicio en la capa Negocio, con los metodos ObtenerClientes, AgregarCliente, EditarCliente, InactivarCliente y ReactivarCliente, que aplican la regla 4 de documentos vigentes y la regla 11. Se decidio que un cliente inactivo no se puede editar y se actualizo la regla 11 del README. Tambien se corrigio EditarVehiculo con un try/finally para que el objeto no quede con el precio anterior si falla el guardado.

## 08/12/2026 09:45 PM

Se creo la clase ReservaServicio en la capa Negocio, con los metodos CrearReserva, EditarReserva, CancelarReserva y RegistrarDevolucion. Tambien se creo el evento propio ReservaCambiada, de tipo EventHandler<ReservaEventArgs>, y la clase ReservaEventArgs. En la devolucion, los dias de retraso se cuentan desde la fecha fin pactada y el recargo es los dias de retraso por el precio por dia mas el 20 %. Del deposito se devuelve lo que queda despues de descontar el recargo, y nunca menos de 0. Los pagos Alquiler y Recargo se arman en Negocio: el deposito se trata como garantia y no como adelanto, el Alquiler se cobra por el total al devolver y el Recargo es solo la parte que supera el deposito.

## 09/12/2026 07:43 PM

Se creo la clase UsuarioServicio en la capa Negocio, con el metodo IniciarSesion, que valida que el usuario y la clave no esten vacios y usa ValidarLogin de UsuarioDatos. Tambien se creo la carpeta Utilidades con la clase Filtros, que tiene el metodo generico Filtrar<T> y recibe la condicion como un delegado Func<T, bool>, y la clase Extensiones, con los metodos de extension AFormatoMoneda, que da formato de moneda con la cultura es-DO, y ContieneSinMayusculas, que busca un texto sin distinguir mayusculas. Ademas se agrego a ReservaServicio el metodo ContarReservasPorEstado, que devuelve un Dictionary con la cantidad de reservas de cada estado.

## 09/12/2026 07:56 PM

Se creo la clase ReporteServicio en la capa Negocio, con el metodo GenerarReporteFlota, que arma el reporte con un StringBuilder y lee las columnas por reflection desde el atributo ColumnaAtributo de Vehiculo, ordenadas por su orden. La busqueda por placa, marca o modelo no distingue mayusculas y los montos usan el formato es-DO. Tambien se crearon los metodos GenerarReporteReservas y GenerarReporteReservasAsync. Este ultimo usa async/await con un CancellationToken para que el reporte se pueda cancelar sin congelar la ventana. Ademas se agrego a ClienteServicio el metodo BuscarClientes, que busca por nombre o cedula sin distinguir mayusculas.

## 09/12/2026 08:05 PM

Se creo el proyecto RentaVehiculos.Presentacion en Windows Forms dentro de la misma solucion RentaVehiculos.slnx, con net9.0-windows igual que las otras capas. Tiene referencia solo a RentaVehiculos.Negocio y no a RentaVehiculos.Datos. Se decidio que los controles de los formularios se crean en el disenador, dentro de InitializeComponent en el archivo Designer.cs, y no por codigo, para que se vean en la vista de diseno de Visual Studio.

## 09/12/2026 08:30 PM

Se renombro Form1 a FrmLogin y se le agregaron en el disenador los controles de usuario, clave y el boton Iniciar sesion. El inicio de sesion se hace a traves de UsuarioServicio y muestra mensajes si el usuario o la clave estan vacios o son incorrectos, si hay un error de base de datos o si ocurre un error inesperado. Tambien se creo FrmMenu con los botones Flota, Clientes, Reservas, Reportes y Cerrar sesion; por ahora solo Cerrar sesion funciona. Program.cs abre primero el login y, si el inicio de sesion es correcto, abre el menu.

## 09/12/2026 08:50 PM

Se creo el formulario FrmFlota con la tabla de la flota y los botones Agregar, Editar, Cambiar estado, Inactivar y Limpiar, todos creados en el disenador. Al seleccionar un vehiculo de la tabla sus datos pasan a los campos, y el tipo no se puede cambiar al editar. Los errores se capturan con catch especificos para formato de numeros, reglas de negocio, datos invalidos, base de datos y errores inesperados. Ademas, el boton Flota del menu ya abre el formulario.

## 09/12/2026 08:52 PM

En FrmFlota el estado ahora solo se lee al agregar un vehiculo, para que un vehiculo Rentado se pueda editar. Al editar se conserva el estado que tiene en la base de datos.

## 10/12/2026 07:37 PM

Se agrego el metodo ObtenerClientesInactivos en ClienteDatos y en ClienteServicio, para poder ver los clientes inactivos y reactivarlos segun la regla 11. Tambien se creo el formulario FrmClientes con la tabla de clientes y los botones Agregar, Editar, Inactivar, Reactivar y Limpiar, todos creados en el disenador. Tiene una busqueda por nombre o cedula que no distingue mayusculas y una casilla Ver inactivos, que muestra los clientes inactivos y activa solo el boton Reactivar. Ademas, el boton Clientes del menu ya abre el formulario.

## 10/12/2026 07:39 PM

En FrmClientes se agrego CurrentCell = null al limpiar los campos, igual que ya tenia FrmFlota, para que despues de Limpiar no quede ningun cliente seleccionado. Tambien se cambio el orden al marcar Ver inactivos: primero se cargan los clientes y despues se limpian los campos, para que la primera fila no deje datos en las cajas.

## 10/12/2026 08:39 PM

Se agrego a ReservaServicio el metodo ObtenerReservas, que devuelve la lista de reservas. Tambien se creo el formulario FrmReservas con la tabla de reservas y los botones Crear reserva, Editar dias, Cancelar reserva, Registrar devolucion y Limpiar, todos creados en el disenador. El formulario se suscribe con dos metodos al evento ReservaCambiada: ActualizarTabla, que recarga la tabla y los combos, y MostrarUltimaAccion, que muestra la ultima accion realizada. Los vehiculos del combo se filtran con una lambda para mostrar solo los que se pueden reservar. Ademas, el boton Reservas del menu ya abre el formulario.

## 10/12/2026 08:53 PM

Se creo el formulario FrmReportes con el reporte de flota, que tiene una busqueda por placa, marca o modelo que no distingue mayusculas, y el reporte de reservas con filtro por estado. Tambien tiene un reporte de reservas asincrono con un boton para cancelarlo sin congelar la ventana, y un resumen por estado que usa el Dictionary de ContarReservasPorEstado. Todos los controles se crearon en el disenador. Ademas, el boton Reportes del menu ya abre el formulario. Con esto quedan creados los seis formularios.

## 10/12/2026 09:09 PM

Los seis formularios quedaron con el mismo estilo que FrmReportes. Ahora son mas grandes, se pueden maximizar para verlos en pantalla completa y sus controles se acomodan al agrandar la ventana: en FrmFlota, FrmClientes y FrmReservas los campos y botones quedan arriba y la tabla crece con la ventana, y en FrmLogin y FrmMenu los controles se mantienen centrados. Los colores son solo blanco y azul claro: fondo blanco, botones planos azul claro y encabezados de las tablas en azul claro. Todo se configuro en el disenador, dentro de InitializeComponent.
