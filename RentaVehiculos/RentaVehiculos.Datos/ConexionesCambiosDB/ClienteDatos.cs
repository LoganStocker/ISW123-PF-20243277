using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class ClienteDatos
{
    public List<Cliente> ObtenerClientes()
    {
        var lista = new List<Cliente>();

        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdCliente, Nombre, Cedula, Licencia,
                              VencimientoCedula, VencimientoLicencia, Activo
                       FROM Clientes
                       WHERE Activo = 1";

        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
            lista.Add(ConvertirACliente(lector));

        return lista;
    }

    public List<Cliente> ObtenerClientesInactivos()
    {
        var lista = new List<Cliente>();

        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdCliente, Nombre, Cedula, Licencia,
                              VencimientoCedula, VencimientoLicencia, Activo
                       FROM Clientes
                       WHERE Activo = 0";

        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
            lista.Add(ConvertirACliente(lector));

        return lista;
    }

    public Cliente? ObtenerClientePorId(int idCliente)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdCliente, Nombre, Cedula, Licencia,
                              VencimientoCedula, VencimientoLicencia, Activo
                       FROM Clientes
                       WHERE IdCliente = @IdCliente";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdCliente", idCliente);

        using var lector = comando.ExecuteReader();

        if (lector.Read())
            return ConvertirACliente(lector);

        return null;
    }

    public void AgregarCliente(Cliente cliente)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"INSERT INTO Clientes
                           (Nombre, Cedula, Licencia, VencimientoCedula,
                            VencimientoLicencia, Activo)
                       OUTPUT INSERTED.IdCliente
                       VALUES
                           (@Nombre, @Cedula, @Licencia, @VencimientoCedula,
                            @VencimientoLicencia, @Activo)";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        comando.Parameters.AddWithValue("@Cedula", cliente.Cedula);
        comando.Parameters.AddWithValue("@Licencia", cliente.Licencia);
        comando.Parameters.AddWithValue("@VencimientoCedula", cliente.VencimientoCedula);
        comando.Parameters.AddWithValue("@VencimientoLicencia", cliente.VencimientoLicencia);
        comando.Parameters.AddWithValue("@Activo", cliente.Activo);

        cliente.IdCliente = (int)comando.ExecuteScalar();
    }

    public void EditarCliente(Cliente cliente)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"UPDATE Clientes
                       SET Nombre = @Nombre,
                           Cedula = @Cedula,
                           Licencia = @Licencia,
                           VencimientoCedula = @VencimientoCedula,
                           VencimientoLicencia = @VencimientoLicencia
                       WHERE IdCliente = @IdCliente";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
        comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        comando.Parameters.AddWithValue("@Cedula", cliente.Cedula);
        comando.Parameters.AddWithValue("@Licencia", cliente.Licencia);
        comando.Parameters.AddWithValue("@VencimientoCedula", cliente.VencimientoCedula);
        comando.Parameters.AddWithValue("@VencimientoLicencia", cliente.VencimientoLicencia);

        comando.ExecuteNonQuery();
    }

    public void InactivarCliente(int idCliente)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"UPDATE Clientes
                       SET Activo = 0
                       WHERE IdCliente = @IdCliente";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdCliente", idCliente);

        comando.ExecuteNonQuery();
    }

    public void ReactivarCliente(int idCliente)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"UPDATE Clientes
                       SET Activo = 1
                       WHERE IdCliente = @IdCliente";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdCliente", idCliente);

        comando.ExecuteNonQuery();
    }

    public bool ExisteCedula(string cedula, int idExcluido)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT COUNT(*) FROM Clientes
                       WHERE Cedula = @Cedula AND IdCliente <> @IdExcluido";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Cedula", cedula);
        comando.Parameters.AddWithValue("@IdExcluido", idExcluido);

        return (int)comando.ExecuteScalar() > 0;
    }

    public bool ExisteLicencia(string licencia, int idExcluido)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT COUNT(*) FROM Clientes
                       WHERE Licencia = @Licencia AND IdCliente <> @IdExcluido";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Licencia", licencia);
        comando.Parameters.AddWithValue("@IdExcluido", idExcluido);

        return (int)comando.ExecuteScalar() > 0;
    }

    private Cliente ConvertirACliente(SqlDataReader lector)
    {
        return new Cliente
        {
            IdCliente = (int)lector["IdCliente"],
            Nombre = (string)lector["Nombre"],
            Cedula = (string)lector["Cedula"],
            Licencia = (string)lector["Licencia"],
            VencimientoCedula = (DateTime)lector["VencimientoCedula"],
            VencimientoLicencia = (DateTime)lector["VencimientoLicencia"],
            Activo = (bool)lector["Activo"]
        };
    }
}
