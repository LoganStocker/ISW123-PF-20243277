using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Servicios;

namespace RentaVehiculos.Presentacion;

public partial class FrmFlota : Form
{
    private readonly VehiculoServicio _vehiculoServicio = new();

    public FrmFlota()
    {
        InitializeComponent();
    }

    private void FrmFlota_Load(object sender, EventArgs e)
    {
        try
        {
            CargarFlota();
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe numeros validos en precio y caballos de fuerza.");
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

    private void CargarFlota()
    {
        dgvVehiculos.DataSource = _vehiculoServicio.ObtenerFlota().ToList();
    }

    private void dgvVehiculos_SelectionChanged(object sender, EventArgs e)
    {
        MostrarVehiculoSeleccionado();
    }

    private void MostrarVehiculoSeleccionado()
    {
        if (dgvVehiculos.CurrentRow?.DataBoundItem is Vehiculo vehiculo)
        {
            if (vehiculo is AutoDeportivo auto)
            {
                txtCaballos.Text = auto.CaballosFuerza.ToString();
                cmbTipo.SelectedIndex = 0;
            }
            else if (vehiculo is Jeepeta jeepeta)
            {
                chkTiene4x4.Checked = jeepeta.Tiene4x4;
                cmbTipo.SelectedIndex = 1;
            }

            txtPlaca.Text = vehiculo.Placa;
            txtMarca.Text = vehiculo.Marca;
            txtModelo.Text = vehiculo.Modelo;
            txtPrecio.Text = vehiculo.PrecioPorDia.ToString();
            cmbEstado.SelectedItem = vehiculo.Estado.ToString();
            cmbTipo.Enabled = false;
        }
    }

    private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCaballos.Enabled = (cmbTipo.SelectedIndex == 0);
        chkTiene4x4.Enabled = (cmbTipo.SelectedIndex == 1);
    }

    private void LimpiarCampos()
    {
        txtPlaca.Clear();
        txtMarca.Clear();
        txtModelo.Clear();
        txtPrecio.Clear();
        txtCaballos.Clear();
        chkTiene4x4.Checked = false;
        cmbTipo.SelectedIndex = -1;
        cmbEstado.SelectedIndex = -1;
        cmbTipo.Enabled = true;
        dgvVehiculos.ClearSelection();
        dgvVehiculos.CurrentCell = null;
    }

    private Vehiculo LeerVehiculoDeCampos()
    {
        Vehiculo vehiculo = cmbTipo.SelectedIndex switch
        {
            0 => new AutoDeportivo { CaballosFuerza = int.Parse(txtCaballos.Text) },
            1 => new Jeepeta { Tiene4x4 = chkTiene4x4.Checked },
            _ => throw new ArgumentException("Selecciona el tipo de vehiculo.")
        };

        vehiculo.Placa = txtPlaca.Text;
        vehiculo.Marca = txtMarca.Text;
        vehiculo.Modelo = txtModelo.Text;
        vehiculo.PrecioPorDia = decimal.Parse(txtPrecio.Text);
        return vehiculo;
    }

    private Vehiculo ObtenerVehiculoSeleccionado()
    {
        return dgvVehiculos.CurrentRow?.DataBoundItem as Vehiculo
            ?? throw new ArgumentException("Selecciona un vehiculo de la tabla.");
    }

    private void MostrarError(string mensaje)
    {
        MessageBox.Show(mensaje, "Flota", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            var vehiculo = LeerVehiculoDeCampos();

            if (cmbEstado.SelectedItem == null)
                throw new ArgumentException("Selecciona el estado.");

            vehiculo.Estado = Enum.Parse<EstadoVehiculo>((string)cmbEstado.SelectedItem);
            _vehiculoServicio.AgregarVehiculo(vehiculo);
            CargarFlota();
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe numeros validos en precio y caballos de fuerza.");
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
            var seleccionado = ObtenerVehiculoSeleccionado();
            var vehiculo = LeerVehiculoDeCampos();
            vehiculo.IdVehiculo = seleccionado.IdVehiculo;
            _vehiculoServicio.EditarVehiculo(vehiculo);
            CargarFlota();
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe numeros validos en precio y caballos de fuerza.");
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

    private void btnCambiarEstado_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionado = ObtenerVehiculoSeleccionado();

            if (cmbEstado.SelectedItem == null)
                throw new ArgumentException("Selecciona el estado.");

            var estado = Enum.Parse<EstadoVehiculo>((string)cmbEstado.SelectedItem);
            _vehiculoServicio.CambiarEstadoVehiculo(seleccionado.IdVehiculo, estado);
            CargarFlota();
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe numeros validos en precio y caballos de fuerza.");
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
            var seleccionado = ObtenerVehiculoSeleccionado();

            var respuesta = MessageBox.Show("Seguro que quieres inactivar este vehiculo?", "Flota",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _vehiculoServicio.InactivarVehiculo(seleccionado.IdVehiculo);
                CargarFlota();
                LimpiarCampos();
            }
        }
        catch (FormatException)
        {
            MostrarError("Escribe numeros validos en precio y caballos de fuerza.");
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
