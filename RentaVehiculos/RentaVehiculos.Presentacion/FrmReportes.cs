using System.Text;
using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Servicios;

namespace RentaVehiculos.Presentacion;

public partial class FrmReportes : Form
{
    private readonly ReporteServicio _reporteServicio = new();
    private readonly ReservaServicio _reservaServicio = new();
    private CancellationTokenSource? _cancelacion;

    public FrmReportes()
    {
        InitializeComponent();
    }

    private EstadoReserva? LeerEstadoFiltro()
    {
        if (cmbEstado.SelectedIndex <= 0)
            return null;

        return Enum.Parse<EstadoReserva>(cmbEstado.Text);
    }

    private void MostrarError(string mensaje)
    {
        MessageBox.Show(mensaje, "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void btnReporteFlota_Click(object sender, EventArgs e)
    {
        try
        {
            txtResultado.Text = _reporteServicio.GenerarReporteFlota(txtBuscar.Text);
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

    private void btnReporteReservas_Click(object sender, EventArgs e)
    {
        try
        {
            txtResultado.Text = _reporteServicio.GenerarReporteReservas(LeerEstadoFiltro());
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

    private async void btnReporteAsync_Click(object sender, EventArgs e)
    {
        _cancelacion = new CancellationTokenSource();
        btnReporteAsync.Enabled = false;
        btnCancelarReporte.Enabled = true;
        txtResultado.Text = "Generando reporte...";

        try
        {
            var estado = LeerEstadoFiltro();
            txtResultado.Text = await _reporteServicio.GenerarReporteReservasAsync(estado, _cancelacion.Token);
        }
        catch (OperationCanceledException)
        {
            txtResultado.Text = "Reporte cancelado.";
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
        finally
        {
            btnReporteAsync.Enabled = true;
            btnCancelarReporte.Enabled = false;
            _cancelacion?.Dispose();
            _cancelacion = null;
        }
    }

    private void btnCancelarReporte_Click(object sender, EventArgs e)
    {
        _cancelacion?.Cancel();
    }

    private void btnResumenEstados_Click(object sender, EventArgs e)
    {
        try
        {
            var conteo = _reservaServicio.ContarReservasPorEstado();
            var sb = new StringBuilder();
            sb.AppendLine("RESUMEN POR ESTADO");

            foreach (var par in conteo)
                sb.AppendLine($"{par.Key}: {par.Value}");

            txtResultado.Text = sb.ToString();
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
}
