namespace RentaVehiculos.Negocio.Servicios;

public class ReservaEventArgs : EventArgs
{
    public int IdReserva { get; }
    public string Accion { get; }
    public DateTime Fecha { get; }

    public ReservaEventArgs(int idReserva, string accion)
    {
        IdReserva = idReserva;
        Accion = accion;
        Fecha = DateTime.Now;
    }
}
