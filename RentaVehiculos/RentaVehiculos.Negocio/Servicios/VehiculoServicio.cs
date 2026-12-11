using RentaVehiculos.Datos.ConexionesCambiosDB;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Negocio.Servicios;

public class VehiculoServicio
{
    private readonly VehiculoDatos _vehiculoDatos = new();
    private readonly ReservaDatos _reservaDatos = new();

    public Flota ObtenerFlota()
    {
        var flota = new Flota();
        foreach (var vehiculo in _vehiculoDatos.ObtenerVehiculos())
            flota.Agregar(vehiculo);
        return flota;
    }

    public Vehiculo? ObtenerVehiculoPorId(int idVehiculo)
    {
        return _vehiculoDatos.ObtenerVehiculoPorId(idVehiculo);
    }

    public void AgregarVehiculo(Vehiculo vehiculo)
    {
        if (_vehiculoDatos.ExistePlaca(vehiculo.Placa, 0))
            throw new ArgumentException("Ya existe un vehiculo con esa placa.");

        _vehiculoDatos.AgregarVehiculo(vehiculo);
    }

    public void EditarVehiculo(Vehiculo vehiculo)
    {
        var existente = _vehiculoDatos.ObtenerVehiculoPorId(vehiculo.IdVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        if (!existente.Activo)
            throw new ReglaNegocioException(9, "Un vehiculo eliminado no se puede editar.");

        if (existente.GetType() != vehiculo.GetType())
            throw new ReglaNegocioException(9, "El tipo de un vehiculo no se puede cambiar.");

        if (_vehiculoDatos.ExistePlaca(vehiculo.Placa, vehiculo.IdVehiculo))
            throw new ArgumentException("Ya existe otro vehiculo con esa placa.");

        vehiculo.Estado = existente.Estado;
        vehiculo.Activo = existente.Activo;

        decimal precioNuevo = vehiculo.PrecioPorDia;
        vehiculo.PrecioPorDia = existente.PrecioPorDia;
        try
        {
            _vehiculoDatos.EditarVehiculo(vehiculo);
        }
        finally
        {
            vehiculo.PrecioPorDia = precioNuevo;
        }

        if (precioNuevo != existente.PrecioPorDia)
            _reservaDatos.CambiarPrecioVehiculo(
                vehiculo.IdVehiculo, precioNuevo, ReglasNegocio.PorcentajeDeposito);
    }

    public void CambiarEstadoVehiculo(int idVehiculo, EstadoVehiculo nuevoEstado)
    {
        var vehiculo = _vehiculoDatos.ObtenerVehiculoPorId(idVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        if (!vehiculo.Activo)
            throw new ReglaNegocioException(9, "Un vehiculo eliminado no se puede editar.");

        if (nuevoEstado == EstadoVehiculo.Rentado)
            throw new ReglaNegocioException(9, "El estado Rentado solo lo asigna una reserva.");

        if (TieneReservaActiva(idVehiculo))
            throw new ReglaNegocioException(9,
                "No se puede cambiar el estado de un vehiculo con una reserva activa.");

        vehiculo.Estado = nuevoEstado;
        _vehiculoDatos.EditarVehiculo(vehiculo);
    }

    public void InactivarVehiculo(int idVehiculo)
    {
        var vehiculo = _vehiculoDatos.ObtenerVehiculoPorId(idVehiculo)
            ?? throw new ArgumentException("El vehiculo no existe.");

        if (!vehiculo.Activo)
            throw new ArgumentException("El vehiculo ya esta eliminado.");

        if (TieneReservaActiva(idVehiculo))
            throw new ReglaNegocioException(9,
                "No se puede eliminar un vehiculo con una reserva activa.");

        _vehiculoDatos.InactivarVehiculo(idVehiculo);
    }

    private bool TieneReservaActiva(int idVehiculo)
    {
        return _reservaDatos.ObtenerReservas()
            .Any(r => r.IdVehiculo == idVehiculo && r.Estado == EstadoReserva.Activa);
    }
}
