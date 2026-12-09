using Microsoft.Data.SqlClient;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class UsuarioDatos
{
    public bool ValidarLogin(string nombreUsuario, string clave)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT COUNT(*) FROM Usuarios
                       WHERE NombreUsuario = @NombreUsuario AND Clave = @Clave";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        comando.Parameters.AddWithValue("@Clave", clave);

        return (int)comando.ExecuteScalar() > 0;
    }
}
