using RentaVehiculos.Datos.ConexionesCambiosDB;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Negocio.Servicios;

public class ReservaServicio
{
    private readonly ReservaDatos _reservaDatos = new();
    private readonly VehiculoDatos _vehiculoDatos = new();
    private readonly ClienteDatos _clienteDatos = new();
    private readonly DepositoDatos _depositoDatos = new();

    public event EventHandler<ReservaEventArgs>? ReservaCambiada;

    public List<Reserva> ObtenerReservas()
    {
        var reservas = _reservaDatos.ObtenerReservas();
        reservas.Sort();
        reservas.Reverse();
        return reservas;
    }

    public Reserva CrearReserva(int idVehiculo, int idCliente, int dias)
    {
        if (dias < 1 || dias > 30)
            throw new ReglaNegocioException(1, "La reserva debe durar entre 1 y 30 dias.");

        var cliente = _clienteDatos.ObtenerClientePorId(idCliente)
            ?? throw new ArgumentException("El cliente no existe.");

        if (!cliente.Activo)
            throw new ReglaNegocioException(11, "Un cliente inactivo no puede hacer reservas.");

        if (cliente.VencimientoCedula.Date < DateTime.Today)
            throw new ReglaNegocioException(4, "La cedula esta vencida.");

        if (cliente.VencimientoLicencia.Date < DateTime.Today)
            throw new ReglaNegocioException(4, "La licencia esta vencida.");

        var vehiculo = _vehiculoDatos.ObtenerVehiculoPorId(idVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        if (!vehiculo.PuedeReservarse())
            throw new ReglaNegocioException(3, "El vehiculo no esta disponible.");

        var reserva = new Reserva
        {
            IdVehiculo = idVehiculo,
            IdCliente = idCliente,
            FechaInicio = DateTime.Today,
            FechaFinPactada = DateTime.Today.AddDays(dias),
            Dias = dias,
            Total = CalcularTotal(vehiculo.PrecioPorDia, dias),
            Estado = EstadoReserva.Activa
        };

        decimal montoDeposito = Math.Round(reserva.Total * ReglasNegocio.PorcentajeDeposito, 2);
        _reservaDatos.AgregarReserva(reserva, montoDeposito);
        OnReservaCambiada(reserva.IdReserva, "Creada");
        return reserva;
    }

    public void EditarReserva(int idReserva, int nuevosDias)
    {
        var reserva = ObtenerReservaActiva(idReserva);

        if (nuevosDias < 1 || nuevosDias > 30)
            throw new ReglaNegocioException(1, "La reserva debe durar entre 1 y 30 dias.");

        var vehiculo = _vehiculoDatos.ObtenerVehiculoPorId(reserva.IdVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        reserva.Dias = nuevosDias;
        reserva.FechaFinPactada = reserva.FechaInicio.Date.AddDays(nuevosDias);
        reserva.Total = CalcularTotal(vehiculo.PrecioPorDia, nuevosDias);

        decimal nuevoDeposito = Math.Round(reserva.Total * ReglasNegocio.PorcentajeDeposito, 2);
        _reservaDatos.EditarReserva(reserva, nuevoDeposito);
        OnReservaCambiada(idReserva, "Editada");
    }

    public void CancelarReserva(int idReserva)
    {
        ObtenerReservaActiva(idReserva);
        _reservaDatos.CancelarReserva(idReserva);
        OnReservaCambiada(idReserva, "Cancelada");
    }

    public void RegistrarDevolucion(int idReserva)
    {
        var reserva = ObtenerReservaActiva(idReserva);

        var vehiculo = _vehiculoDatos.ObtenerVehiculoPorId(reserva.IdVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        var deposito = _depositoDatos.ObtenerDepositoPorReserva(idReserva)
            ?? throw new ArgumentException("El deposito de la reserva no existe.");

        DateTime fechaDevolucion = DateTime.Today;
        DateTime fechaEsperada = reserva.FechaFinPactada.Date;
        int diasRetraso = Math.Max(0, (fechaDevolucion - fechaEsperada).Days);
        decimal recargo = Math.Round(
            diasRetraso * vehiculo.PrecioPorDia * (1 + ReglasNegocio.RecargoPorDiaTarde), 2);
        decimal montoDevuelto = Math.Max(0, deposito.Monto - recargo);

        var pagos = new List<Pago>();

        if (reserva.Total > 0)
            pagos.Add(new Pago
            {
                IdReserva = idReserva,
                Concepto = ConceptoPago.Alquiler,
                FechaPago = fechaDevolucion,
                Monto = reserva.Total
            });

        decimal recargoPendiente = Math.Max(0, recargo - deposito.Monto);

        if (recargoPendiente > 0)
            pagos.Add(new Pago
            {
                IdReserva = idReserva,
                Concepto = ConceptoPago.Recargo,
                FechaPago = fechaDevolucion,
                Monto = recargoPendiente
            });

        _reservaDatos.RegistrarDevolucion(
            idReserva, fechaDevolucion, diasRetraso, recargo, montoDevuelto, pagos);
        OnReservaCambiada(idReserva, "Devuelta");
    }

    public Dictionary<EstadoReserva, int> ContarReservasPorEstado()
    {
        var conteo = new Dictionary<EstadoReserva, int>();

        foreach (var reserva in _reservaDatos.ObtenerReservas())
        {
            if (conteo.ContainsKey(reserva.Estado))
                conteo[reserva.Estado]++;
            else
                conteo[reserva.Estado] = 1;
        }

        return conteo;
    }

    private static decimal CalcularTotal(decimal precioPorDia, int dias)
    {
        return precioPorDia * dias;
    }

    private Reserva ObtenerReservaActiva(int idReserva)
    {
        var reserva = _reservaDatos.ObtenerReservaPorId(idReserva)
            ?? throw new ArgumentException("La reserva no existe.");

        if (reserva.Estado != EstadoReserva.Activa)
            throw new ReglaNegocioException(10,
                "Solo una reserva activa se puede editar, cancelar o devolver.");

        return reserva;
    }

    private void OnReservaCambiada(int idReserva, string accion)
    {
        ReservaCambiada?.Invoke(this, new ReservaEventArgs(idReserva, accion));
    }
}
