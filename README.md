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
