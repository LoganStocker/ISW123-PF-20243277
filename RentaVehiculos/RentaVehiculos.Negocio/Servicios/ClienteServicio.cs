using RentaVehiculos.Datos.ConexionesCambiosDB;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Utilidades;

namespace RentaVehiculos.Negocio.Servicios;

public class ClienteServicio
{
    private readonly ClienteDatos _clienteDatos = new();
    private readonly ReservaDatos _reservaDatos = new();

    public List<Cliente> ObtenerClientes()
    {
        return _clienteDatos.ObtenerClientes();
    }

    public List<Cliente> ObtenerClientesInactivos()
    {
        return _clienteDatos.ObtenerClientesInactivos();
    }

    public List<Cliente> BuscarClientes(string texto)
    {
        return Filtros.Filtrar(_clienteDatos.ObtenerClientes(), c =>
            c.Nombre.ContieneSinMayusculas(texto) ||
            c.Cedula.ContieneSinMayusculas(texto));
    }

    public void AgregarCliente(Cliente cliente)
    {
        ValidarDocumentosVigentes(cliente);

        if (_clienteDatos.ExisteCedula(cliente.Cedula, 0))
            throw new ArgumentException("Ya existe un cliente con esa cedula.");

        if (_clienteDatos.ExisteLicencia(cliente.Licencia, 0))
            throw new ArgumentException("Ya existe un cliente con esa licencia.");

        _clienteDatos.AgregarCliente(cliente);
    }

    public void EditarCliente(Cliente cliente)
    {
        var existente = _clienteDatos.ObtenerClientePorId(cliente.IdCliente)
            ?? throw new ArgumentException("El cliente no existe.");

        if (!existente.Activo)
            throw new ReglaNegocioException(11, "Un cliente inactivo no se puede editar.");

        ValidarDocumentosVigentes(cliente);

        if (_clienteDatos.ExisteCedula(cliente.Cedula, cliente.IdCliente))
            throw new ArgumentException("Ya existe otro cliente con esa cedula.");

        if (_clienteDatos.ExisteLicencia(cliente.Licencia, cliente.IdCliente))
            throw new ArgumentException("Ya existe otro cliente con esa licencia.");

        cliente.Activo = existente.Activo;
        _clienteDatos.EditarCliente(cliente);
    }

    public void InactivarCliente(int idCliente)
    {
        var cliente = _clienteDatos.ObtenerClientePorId(idCliente)
            ?? throw new ArgumentException("El cliente no existe.");

        if (!cliente.Activo)
            throw new ArgumentException("El cliente ya esta inactivo.");

        bool tieneReservaActiva = _reservaDatos.ObtenerReservas()
            .Any(r => r.IdCliente == idCliente && r.Estado == EstadoReserva.Activa);

        if (tieneReservaActiva)
            throw new ReglaNegocioException(11,
                "No se puede inactivar un cliente con una reserva activa.");

        _clienteDatos.InactivarCliente(idCliente);
    }

    public void ReactivarCliente(int idCliente)
    {
        var cliente = _clienteDatos.ObtenerClientePorId(idCliente)
            ?? throw new ArgumentException("El cliente no existe.");

        if (cliente.Activo)
            throw new ArgumentException("El cliente ya esta activo.");

        _clienteDatos.ReactivarCliente(idCliente);
    }

    private static void ValidarDocumentosVigentes(Cliente cliente)
    {
        if (cliente.VencimientoCedula.Date < DateTime.Today)
            throw new ReglaNegocioException(4, "La cedula esta vencida.");

        if (cliente.VencimientoLicencia.Date < DateTime.Today)
            throw new ReglaNegocioException(4, "La licencia esta vencida.");
    }
}
