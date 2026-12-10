using Microsoft.Data.SqlClient;
using RentaVehiculos.Negocio.Servicios;

namespace RentaVehiculos.Presentacion;

public partial class FrmLogin : Form
{
    private readonly UsuarioServicio _usuarioServicio = new();

    public FrmLogin()
    {
        InitializeComponent();
    }

    private void btnIniciarSesion_Click(object sender, EventArgs e)
    {
        try
        {
            if (_usuarioServicio.IniciarSesion(txtUsuario.Text, txtClave.Text))
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show("Usuario o clave incorrectos.", "Inicio de sesion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Inicio de sesion",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (SqlException)
        {
            MessageBox.Show("Error de base de datos. Verifica la conexion.", "Inicio de sesion",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error inesperado: " + ex.Message, "Inicio de sesion",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
