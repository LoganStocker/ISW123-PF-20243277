using RentaVehiculos.Datos.ConexionesCambiosDB;

namespace RentaVehiculos.Negocio.Servicios;

public class UsuarioServicio
{
    private readonly UsuarioDatos _usuarioDatos = new();

    public bool IniciarSesion(string nombreUsuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El usuario es obligatorio.");

        if (string.IsNullOrWhiteSpace(clave))
            throw new ArgumentException("La clave es obligatoria.");

        return _usuarioDatos.ValidarLogin(nombreUsuario, clave);
    }
}
