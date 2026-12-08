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
