using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class DepositoDatos
{
    public Deposito? ObtenerDepositoPorReserva(int idReserva)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdDeposito, IdReserva, Monto, FechaDeposito, MontoDevuelto
                       FROM Depositos
                       WHERE IdReserva = @IdReserva";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdReserva", idReserva);

        using var lector = comando.ExecuteReader();

        if (lector.Read())
        {
            decimal? montoDevuelto = lector["MontoDevuelto"] is decimal devuelto ? devuelto : null;

            return new Deposito(
                (int)lector["IdDeposito"],
                (int)lector["IdReserva"],
                (decimal)lector["Monto"],
                (DateTime)lector["FechaDeposito"],
                montoDevuelto);
        }

        return null;
    }
}
