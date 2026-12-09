using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class PagoDatos
{
    public List<Pago> ObtenerPagosPorReserva(int idReserva)
    {
        var lista = new List<Pago>();

        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdPago, IdReserva, Concepto, Monto, FechaPago
                       FROM Pagos
                       WHERE IdReserva = @IdReserva";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdReserva", idReserva);

        using var lector = comando.ExecuteReader();

        while (lector.Read())
        {
            lista.Add(new Pago
            {
                IdPago = (int)lector["IdPago"],
                IdReserva = (int)lector["IdReserva"],
                Concepto = Enum.Parse<ConceptoPago>((string)lector["Concepto"]),
                Monto = (decimal)lector["Monto"],
                FechaPago = (DateTime)lector["FechaPago"]
            });
        }

        return lista;
    }
}
