# Renta de Vehiculos

## Que problema resuelve

RentaVehiculos es un sistema para una empresa dominicana de renta de vehiculos que hoy lleva su flota y sus reservas en cuaderno o en Excel. Con ese metodo no se sabe con certeza que vehiculo esta disponible, se puede rentar el mismo vehiculo a dos clientes y los dias, el total y los recargos se calculan a mano, con errores.

El sistema lleva la flota (autos deportivos y jeepetas) con su estado, registra las reservas con un maximo de 30 dias y calcula solo el total y el deposito del 40 por ciento. Al devolver el vehiculo registra la fecha real, calcula el recargo por cada dia de retraso y devuelve el deposito menos ese recargo.

Dentro de esa misma idea, el sistema tambien evita otros dos problemas: el dinero que no cuadra, porque cada deposito y cada pago queda registrado, y el alquiler a clientes con la cedula o la licencia vencida o mal anotada, porque esos datos se validan antes de guardarlos.

## Reglas de negocio

1. La reserva dura minimo 1 dia y maximo 30, y empieza en la fecha actual. No se aceptan fechas de inicio pasadas ni futuras. Fuera de ese rango no se guarda.
2. El deposito es el 40 % del valor total del alquiler (precio por dia x dias).
3. Un vehiculo solo se reserva si esta Disponible. Al reservar pasa a Rentado y al devolverlo vuelve a Disponible. Mantenimiento no se puede reservar.
4. El cliente debe tener cedula y licencia vigentes en la fecha de la reserva. La cedula tiene 11 digitos, sin caracteres especiales, y la licencia una letra seguida de 9 digitos. No se pueden registrar ni editar documentos vencidos.
5. Cada dia de retraso en la devolucion se cobra al precio normal del vehiculo mas un recargo del 20 % del precio por dia.
6. La devolucion se registra con la fecha actual. Si es tardia, queda registrado en la reserva con los dias de retraso. Si el vehiculo se devuelve a tiempo, se devuelve el deposito completo. Si hay recargo, se descuenta del deposito y se devuelve la diferencia. Si el recargo es mayor que el deposito, el cliente paga lo que resta.
7. Una reserva activa se puede cancelar. El vehiculo vuelve a Disponible y se devuelve el deposito completo.
8. Al editar una reserva activa o el precio de un vehiculo, se recalculan dias, total y deposito de las reservas activas afectadas. Las reservas devueltas y canceladas no cambian.
9. El tipo de un vehiculo no se puede cambiar. Su estado solo cambia entre Disponible y Mantenimiento, y no si tiene una reserva activa. Un vehiculo se puede eliminar solo si no tiene una reserva activa; eliminarlo solo lo deja inactivo y conserva el historial de sus reservas y pagos. Un vehiculo eliminado no se vuelve a usar. Un vehiculo inactivo no se puede editar ni cambiar de estado.
10. Solo una reserva Activa se puede editar, cancelar o devolver. Las reservas Devueltas y Canceladas no se modifican.
11. Un cliente solo se puede inactivar si no tiene una reserva Activa. Un cliente inactivo no puede hacer reservas. Un cliente inactivo no se puede editar. Los clientes no se eliminan, solo se inactivan, para conservar el historial, y un cliente inactivo se puede reactivar.

## Como usarlo

Requisitos: Windows, Visual Studio 2022 (version 17.14 o superior) o Visual Studio 2026 con la carga de trabajo "Desarrollo de escritorio con .NET", .NET 9, y SQL Server (Express o Developer) con SQL Server Management Studio.

1. Clona el repositorio: git clone https://github.com/LoganStocker/ISW123-PF-20243277.git (o en Visual Studio: Git, Clonar repositorio).
2. Abre SQL Server Management Studio, conectate a tu servidor local y ejecuta el archivo BaseDeDatos/RentaVehiculosDB.sql. Crea la base RentaVehiculosDB con sus tablas y el usuario Logan.
3. Opcional, para probar con datos: ejecuta BaseDeDatos/DatosPrueba.sql. Crea vehiculos, clientes y reservas de prueba con fechas pasadas. Se puede ejecutar varias veces y conviene ejecutarlo justo antes de probar, porque las fechas se calculan con el dia en que se ejecuta.
4. Abre RentaVehiculos/RentaVehiculos.slnx con Visual Studio. En el Explorador de soluciones, haz clic derecho sobre RentaVehiculos.Presentacion y elige "Establecer como proyecto de inicio" (si no lo esta ya). Pulsa F5.
5. Inicia sesion con el usuario Logan y la clave 062606.

El programa se conecta con Server=. y autenticacion de Windows. Si tu SQL Server tiene otro nombre de instancia, cambia la constante de conexion en RentaVehiculos.Datos/ConexionesCambiosDB/ConexionBD.cs.

Que probar:
- Flota: agrega un vehiculo, editalo, cambia su estado e inactivalo. Cambia el precio de uno rentado y mira como se recalcula su reserva activa.
- Clientes: agrega un cliente, busca por nombre sin importar mayusculas, inactivalo y reactivalo con "Ver inactivos".
- Reservas: crea una reserva con 31 dias (regla 1) y otra con Pedro Santana, que tiene la cedula vencida (regla 4). Crea una valida, cancelala y mira como el vehiculo vuelve a estar disponible.
- Devolucion tardia: con los datos de prueba, registra la devolucion de la reserva activa de 5 dias de duracion (es la del Porsche). Se calculan los dias de retraso, el recargo y el deposito devuelto, y se guardan los pagos de Alquiler y Recargo.
- Reportes: genera el reporte de flota buscando "porsche", y el reporte de reservas asincrono; cancelalo a la mitad.

## Donde esta cada requisito

Las rutas empiezan en la carpeta RentaVehiculos/ del repositorio. Datos es RentaVehiculos.Datos, Negocio es RentaVehiculos.Negocio y Presentacion es RentaVehiculos.Presentacion.

| Requisito | Archivo y metodo |
|-----------|------------------|
| Validaciones con if y switch | Negocio/Servicios/ReservaServicio.cs, CrearReserva (reglas 1, 3, 4 y 11). Negocio/Servicios/VehiculoServicio.cs, EditarVehiculo y CambiarEstadoVehiculo (regla 9). Datos/ConexionesCambiosDB/VehiculoDatos.cs, AgregarVehiculo y EditarVehiculo (switch con patrones de tipo) |
| Expresion switch con patrones | Datos/ConexionesCambiosDB/VehiculoDatos.cs, ConvertirAVehiculo. Presentacion/FrmFlota.cs, LeerVehiculoDeCampos. Datos/ConexionesCambiosDB/ReservaDatos.cs, ConvertirAReserva (patron is DateTime fecha) |
| Ciclos sobre List | Negocio/Servicios/ReporteServicio.cs, GenerarReporteFlota y GenerarReporteReservas (foreach). Negocio/Utilidades/Filtros.cs, Filtrar |
| Ciclos sobre Dictionary | Negocio/Servicios/ReservaServicio.cs, ContarReservasPorEstado (llena un Dictionary). Presentacion/FrmReportes.cs, btnResumenEstados_Click (foreach sobre el Dictionary) |
| Evento propio con EventHandler<T> y 2 suscriptores | Negocio/Servicios/ReservaServicio.cs, event ReservaCambiada (EventHandler<ReservaEventArgs>) y OnReservaCambiada. Negocio/Servicios/ReservaEventArgs.cs. Suscriptores en Presentacion/FrmReservas.cs, constructor: ActualizarTabla y MostrarUltimaAccion |
| Delegados o lambdas para filtrar | Negocio/Utilidades/Filtros.cs, Filtrar (recibe un Func). Usos: Presentacion/FrmReservas.cs, CargarCombos. Negocio/Servicios/ReporteServicio.cs, GenerarReporteFlota. Negocio/Servicios/ClienteServicio.cs, BuscarClientes. Negocio/Servicios/VehiculoServicio.cs, TieneReservaActiva (Any con lambda) |
| Operacion async/await con cancelacion | Negocio/Servicios/ReporteServicio.cs, GenerarReporteReservasAsync (recibe un CancellationToken). Presentacion/FrmReportes.cs, btnReporteAsync_Click y btnCancelarReporte_Click |
| Excepcion propia | Datos/Modelos/ReglaNegocioException.cs. Se lanza en Negocio/Servicios/ReservaServicio.cs, VehiculoServicio.cs y ClienteServicio.cs |
| try/catch especificos y ningun dato invalido cierra el programa | Presentacion/FrmFlota.cs, btnAgregar_Click y los demas botones (catch de FormatException, ReglaNegocioException, ArgumentException, SqlException y Exception). Igual en FrmClientes.cs, FrmReservas.cs, FrmLogin.cs y FrmReportes.cs. Datos/ConexionesCambiosDB/ReservaDatos.cs, AgregarReserva (transaccion con Rollback) |
| enum | Datos/Modelos/EstadoVehiculo.cs, EstadoReserva.cs y ConceptoPago.cs |
| record | Datos/Modelos/Deposito.cs |
| Generico | Negocio/Utilidades/Filtros.cs, Filtrar<T> |
| 2 metodos de extension | Negocio/Utilidades/Extensiones.cs, AFormatoMoneda y ContieneSinMayusculas |
| Clase base abstracta con 2 hijas | Datos/Modelos/Vehiculo.cs (abstracta), AutoDeportivo.cs y Jeepeta.cs |
| Interfaz propia | Datos/Modelos/IReservable.cs, PuedeReservarse (implementada en Vehiculo.cs) |
| Propiedades con validacion | Datos/Modelos/Vehiculo.cs, Placa y PrecioPorDia. Cliente.cs, Nombre, Cedula y Licencia. Reserva.cs, Dias. Pago.cs, Monto. AutoDeportivo.cs, CaballosFuerza |
| IComparable | Datos/Modelos/Reserva.cs, CompareTo (por FechaInicio). Se usa en Negocio/Servicios/ReservaServicio.cs, ObtenerReservas (Sort y Reverse) |
| IEnumerable | Datos/Modelos/Flota.cs, GetEnumerator con yield return. Se usa en Negocio/Servicios/VehiculoServicio.cs, ObtenerFlota |
| Atributo propio leido con reflection | Datos/Modelos/ColumnaAtributo.cs. Se aplica en Datos/Modelos/Vehiculo.cs. Se lee en Negocio/Servicios/ReporteServicio.cs, ObtenerColumnas (GetCustomAttribute) |
| Reporte con StringBuilder y formato es-DO | Negocio/Servicios/ReporteServicio.cs, GenerarReporteFlota y GenerarReporteReservas. Negocio/Utilidades/Extensiones.cs, AFormatoMoneda (CultureInfo es-DO) |
| Busqueda sin importar mayusculas | Negocio/Utilidades/Extensiones.cs, ContieneSinMayusculas (OrdinalIgnoreCase). Se usa en ReporteServicio.cs, GenerarReporteFlota, y en ClienteServicio.cs, BuscarClientes |
| Interfaz clara y codigo en varias clases | Presentacion/FrmLogin.cs, FrmMenu.cs, FrmFlota.cs, FrmClientes.cs, FrmReservas.cs y FrmReportes.cs. Tres capas: Datos, Negocio y Presentacion |
| README y bitacora | README.md y BITACORA.md en la raiz del repositorio |
