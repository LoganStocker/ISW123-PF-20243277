using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Servicios;
using RentaVehiculos.Negocio.Utilidades;

namespace RentaVehiculos.Presentacion;

public partial class FrmReservas : Form
{
    private readonly ReservaServicio _reservaServicio = new();
    private readonly VehiculoServicio _vehiculoServicio = new();
    private readonly ClienteServicio _clienteServicio = new();

    public FrmReservas()
    {
        InitializeComponent();
        _reservaServicio.ReservaCambiada += ActualizarTabla;
        _reservaServicio.ReservaCambiada += MostrarUltimaAccion;
    }

    private void FrmReservas_Load(object sender, EventArgs e)
    {
        try
        {
            CargarReservas();
            CargarCombos();
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe un numero entero valido en los dias.");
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

    private void CargarReservas()
    {
        dgvReservas.DataSource = _reservaServicio.ObtenerReservas();
    }

    private void CargarCombos()
    {
        cmbVehiculo.DisplayMember = "Placa";
        cmbVehiculo.ValueMember = "IdVehiculo";
        cmbVehiculo.DataSource = Filtros.Filtrar(_vehiculoServicio.ObtenerFlota(), v => v.PuedeReservarse());

        cmbCliente.DisplayMember = "Nombre";
        cmbCliente.ValueMember = "IdCliente";
        cmbCliente.DataSource = _clienteServicio.ObtenerClientes();
    }

    private void cmbVehiculo_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Vehiculo vehiculo)
            e.Value = $"{vehiculo.Placa} - {vehiculo.Marca} {vehiculo.Modelo}";
    }

    private void dgvReservas_SelectionChanged(object sender, EventArgs e)
    {
        MostrarReservaSeleccionada();
    }

    private void MostrarReservaSeleccionada()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is Reserva reserva)
        {
            txtDias.Text = reserva.Dias.ToString();
            cmbVehiculo.Enabled = false;
            cmbCliente.Enabled = false;
        }
    }

    private Reserva ObtenerReservaSeleccionada()
    {
        return dgvReservas.CurrentRow?.DataBoundItem as Reserva
            ?? throw new ArgumentException("Selecciona una reserva de la tabla.");
    }

    private int LeerDias()
    {
        return int.Parse(txtDias.Text);
    }

    private void LimpiarCampos()
    {
        dgvReservas.ClearSelection();
        dgvReservas.CurrentCell = null;
        txtDias.Clear();
        cmbVehiculo.SelectedIndex = -1;
        cmbCliente.SelectedIndex = -1;
        cmbVehiculo.Enabled = true;
        cmbCliente.Enabled = true;
    }

    private void MostrarError(string mensaje)
    {
        MessageBox.Show(mensaje, "Reservas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ActualizarTabla(object? sender, ReservaEventArgs e)
    {
        CargarReservas();
        CargarCombos();
    }

    private void MostrarUltimaAccion(object? sender, ReservaEventArgs e)
    {
        lblUltimaAccion.Text = $"Reserva {e.IdReserva}: {e.Accion} ({e.Fecha:HH:mm:ss})";
    }

    private void btnCrear_Click(object sender, EventArgs e)
    {
        try
        {
            int dias = LeerDias();

            if (cmbVehiculo.SelectedValue is not int idVehiculo)
                throw new ArgumentException("Selecciona un vehiculo.");

            if (cmbCliente.SelectedValue is not int idCliente)
                throw new ArgumentException("Selecciona un cliente.");

            var reserva = _reservaServicio.CrearReserva(idVehiculo, idCliente, dias);
            LimpiarCampos();
            MessageBox.Show($"Reserva {reserva.IdReserva} creada. Total: {reserva.Total.AFormatoMoneda()}",
                "Reservas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (FormatException)
        {
            MostrarError("Escribe un numero entero valido en los dias.");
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
            var seleccionada = ObtenerReservaSeleccionada();
            int dias = LeerDias();
            _reservaServicio.EditarReserva(seleccionada.IdReserva, dias);
            LimpiarCampos();
        }
        catch (FormatException)
        {
            MostrarError("Escribe un numero entero valido en los dias.");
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

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionada = ObtenerReservaSeleccionada();

            var respuesta = MessageBox.Show("Seguro que quieres cancelar esta reserva?", "Reservas",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _reservaServicio.CancelarReserva(seleccionada.IdReserva);
                LimpiarCampos();
            }
        }
        catch (FormatException)
        {
            MostrarError("Escribe un numero entero valido en los dias.");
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

    private void btnDevolver_Click(object sender, EventArgs e)
    {
        try
        {
            var seleccionada = ObtenerReservaSeleccionada();

            var respuesta = MessageBox.Show("Seguro que quieres registrar la devolucion?", "Reservas",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _reservaServicio.RegistrarDevolucion(seleccionada.IdReserva);
                LimpiarCampos();
            }
        }
        catch (FormatException)
        {
            MostrarError("Escribe un numero entero valido en los dias.");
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
