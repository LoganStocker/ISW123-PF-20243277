using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class VehiculoDatos
{
    public List<Vehiculo> ObtenerVehiculos()
    {
        var lista = new List<Vehiculo>();

        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdVehiculo, Placa, Marca, Modelo, Tipo, PrecioPorDia,
                              Estado, CaballosFuerza, Tiene4x4, Activo
                       FROM Vehiculos
                       WHERE Activo = 1";

        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
            lista.Add(ConvertirAVehiculo(lector));

        return lista;
    }

    public Vehiculo? ObtenerVehiculoPorId(int idVehiculo)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdVehiculo, Placa, Marca, Modelo, Tipo, PrecioPorDia,
                              Estado, CaballosFuerza, Tiene4x4, Activo
                       FROM Vehiculos
                       WHERE IdVehiculo = @IdVehiculo";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdVehiculo", idVehiculo);

        using var lector = comando.ExecuteReader();

        if (lector.Read())
            return ConvertirAVehiculo(lector);

        return null;
    }

    public void AgregarVehiculo(Vehiculo vehiculo)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"INSERT INTO Vehiculos
                           (Placa, Marca, Modelo, Tipo, PrecioPorDia, Estado,
                            CaballosFuerza, Tiene4x4, Activo)
                       OUTPUT INSERTED.IdVehiculo
                       VALUES
                           (@Placa, @Marca, @Modelo, @Tipo, @PrecioPorDia, @Estado,
                            @CaballosFuerza, @Tiene4x4, @Activo)";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Placa", vehiculo.Placa);
        comando.Parameters.AddWithValue("@Marca", vehiculo.Marca);
        comando.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
        comando.Parameters.AddWithValue("@PrecioPorDia", vehiculo.PrecioPorDia);
        comando.Parameters.AddWithValue("@Estado", vehiculo.Estado.ToString());
        comando.Parameters.AddWithValue("@Activo", vehiculo.Activo);

        switch (vehiculo)
        {
            case AutoDeportivo auto:
                comando.Parameters.AddWithValue("@Tipo", "AutoDeportivo");
                comando.Parameters.AddWithValue("@CaballosFuerza", auto.CaballosFuerza);
                comando.Parameters.AddWithValue("@Tiene4x4", DBNull.Value);
                break;
            case Jeepeta jeepeta:
                comando.Parameters.AddWithValue("@Tipo", "Jeepeta");
                comando.Parameters.AddWithValue("@CaballosFuerza", DBNull.Value);
                comando.Parameters.AddWithValue("@Tiene4x4", jeepeta.Tiene4x4);
                break;
            default:
                throw new ArgumentException("Tipo de vehiculo no soportado.");
        }

        vehiculo.IdVehiculo = (int)comando.ExecuteScalar();
    }

    public void EditarVehiculo(Vehiculo vehiculo)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"UPDATE Vehiculos
                       SET Placa = @Placa,
                           Marca = @Marca,
                           Modelo = @Modelo,
                           PrecioPorDia = @PrecioPorDia,
                           Estado = @Estado,
                           CaballosFuerza = @CaballosFuerza,
                           Tiene4x4 = @Tiene4x4
                       WHERE IdVehiculo = @IdVehiculo";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdVehiculo", vehiculo.IdVehiculo);
        comando.Parameters.AddWithValue("@Placa", vehiculo.Placa);
        comando.Parameters.AddWithValue("@Marca", vehiculo.Marca);
        comando.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
        comando.Parameters.AddWithValue("@PrecioPorDia", vehiculo.PrecioPorDia);
        comando.Parameters.AddWithValue("@Estado", vehiculo.Estado.ToString());

        switch (vehiculo)
        {
            case AutoDeportivo auto:
                comando.Parameters.AddWithValue("@CaballosFuerza", auto.CaballosFuerza);
                comando.Parameters.AddWithValue("@Tiene4x4", DBNull.Value);
                break;
            case Jeepeta jeepeta:
                comando.Parameters.AddWithValue("@CaballosFuerza", DBNull.Value);
                comando.Parameters.AddWithValue("@Tiene4x4", jeepeta.Tiene4x4);
                break;
            default:
                throw new ArgumentException("Tipo de vehiculo no soportado.");
        }

        comando.ExecuteNonQuery();
    }

    public void InactivarVehiculo(int idVehiculo)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"UPDATE Vehiculos
                       SET Activo = 0
                       WHERE IdVehiculo = @IdVehiculo";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdVehiculo", idVehiculo);

        comando.ExecuteNonQuery();
    }

    public bool ExistePlaca(string placa, int idExcluido)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT COUNT(*) FROM Vehiculos
                       WHERE Placa = @Placa AND IdVehiculo <> @IdExcluido";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Placa", placa);
        comando.Parameters.AddWithValue("@IdExcluido", idExcluido);

        return (int)comando.ExecuteScalar() > 0;
    }

    private Vehiculo ConvertirAVehiculo(SqlDataReader lector)
    {
        Vehiculo vehiculo = (string)lector["Tipo"] switch
        {
            "AutoDeportivo" => new AutoDeportivo { CaballosFuerza = (int)lector["CaballosFuerza"] },
            "Jeepeta" => new Jeepeta { Tiene4x4 = (bool)lector["Tiene4x4"] },
            _ => throw new InvalidOperationException("Tipo de vehiculo desconocido en la base de datos.")
        };

        vehiculo.IdVehiculo = (int)lector["IdVehiculo"];
        vehiculo.Placa = (string)lector["Placa"];
        vehiculo.Marca = (string)lector["Marca"];
        vehiculo.Modelo = (string)lector["Modelo"];
        vehiculo.PrecioPorDia = (decimal)lector["PrecioPorDia"];
        vehiculo.Estado = Enum.Parse<EstadoVehiculo>((string)lector["Estado"]);
        vehiculo.Activo = (bool)lector["Activo"];

        return vehiculo;
    }
}
