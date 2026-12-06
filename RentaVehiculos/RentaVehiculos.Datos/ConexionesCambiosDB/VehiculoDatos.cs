using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class VehiculoDatos
{
    public List<Vehiculo> ObtenerTodos()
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

    public Vehiculo? ObtenerPorId(int idVehiculo)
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
