using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Servicios;

namespace RentaVehiculos.Presentacion;

public partial class FrmClientes : Form
{
    private readonly ClienteServicio _clienteServicio = new();

    public FrmClientes()
    {
        InitializeComponent();
    }

    private void FrmClientes_Load(object sender, EventArgs e)
    {
        try
        {
            CargarClientes();
            LimpiarCampos();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void CargarClientes()
    {
        dgvClientes.DataSource = chkVerInactivos.Checked
            ? _clienteServicio.ObtenerClientesInactivos()
            : _clienteServicio.ObtenerClientes();
    }

    private void chkVerInactivos_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            bool ver = chkVerInactivos.Checked;
            txtBuscar.Enabled = !ver;
            btnBuscar.Enabled = !ver;
            btnAgregar.Enabled = !ver;
            btnEditar.Enabled = !ver;
            btnInactivar.Enabled = !ver;
            btnReactivar.Enabled = ver;
            CargarClientes();
            LimpiarCampos();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void dgvClientes_SelectionChanged(object sender, EventArgs e)
    {
        MostrarClienteSeleccionado();
    }

    private void MostrarClienteSeleccionado()
    {
        if (dgvClientes.CurrentRow?.DataBoundItem is Cliente cliente)
        {
            txtNombre.Text = cliente.Nombre;
            txtCedula.Text = cliente.Cedula;
            txtLicencia.Text = cliente.Licencia;
            dtpVencCedula.Value = cliente.VencimientoCedula;
            dtpVencLicencia.Value = cliente.VencimientoLicencia;
        }
    }

    private Cliente ObtenerClienteSeleccionado()
    {
        return dgvClientes.CurrentRow?.DataBoundItem as Cliente
            ?? throw new ArgumentException("Selecciona un cliente de la tabla.");
    }

    private Cliente LeerClienteDeCampos()
    {
        return new Cliente
        {
            Nombre = txtNombre.Text,
            Cedula = txtCedula.Text,
            Licencia = txtLicencia.Text,
            VencimientoCedula = dtpVencCedula.Value.Date,
            VencimientoLicencia = dtpVencLicencia.Value.Date
        };
    }

    private void LimpiarCampos()
    {
        dgvClientes.CurrentCell = null;
        dgvClientes.ClearSelection();
        txtNombre.Clear();
        txtCedula.Clear();
        txtLicencia.Clear();
        dtpVencCedula.Value = DateTime.Today;
        dtpVencLicencia.Value = DateTime.Today;
    }

    private void MostrarError(string mensaje)
    {
        MessageBox.Show(mensaje, "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            var cliente = LeerClienteDeCampos();
            _clienteServicio.AgregarCliente(cliente);
            CargarClientes();
            LimpiarCampos();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void btnEditar_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionado = ObtenerClienteSeleccionado();
            var cliente = LeerClienteDeCampos();
            cliente.IdCliente = seleccionado.IdCliente;
            _clienteServicio.EditarCliente(cliente);
            CargarClientes();
            LimpiarCampos();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void btnInactivar_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionado = ObtenerClienteSeleccionado();

            var respuesta = MessageBox.Show("Seguro que quieres inactivar este cliente?", "Clientes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _clienteServicio.InactivarCliente(seleccionado.IdCliente);
                CargarClientes();
                LimpiarCampos();
            }
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void btnReactivar_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionado = ObtenerClienteSeleccionado();
            _clienteServicio.ReactivarCliente(seleccionado.IdCliente);
            CargarClientes();
            LimpiarCampos();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                CargarClientes();
            else
                dgvClientes.DataSource = _clienteServicio.BuscarClientes(txtBuscar.Text);
        }
        catch (ReglaNegocioException ex)
        {
            MostrarError($"Regla {ex.NumeroRegla}: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            MostrarError(ex.Message);
        }
        catch (SqlException)
        {
            MostrarError("Error de base de datos. Verifica la conexion.");
        }
        catch (Exception ex)
        {
            MostrarError("Error inesperado: " + ex.Message);
        }
    }

    private void btnLimpiar_Click(object sender, EventArgs e)
    {
        LimpiarCampos();
    }
}
