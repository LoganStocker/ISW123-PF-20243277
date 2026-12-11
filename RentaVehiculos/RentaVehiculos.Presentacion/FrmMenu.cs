namespace RentaVehiculos.Presentacion;

public partial class FrmMenu : Form
{
    public FrmMenu()
    {
        InitializeComponent();
    }

    private void btnFlota_Click(object sender, EventArgs e)
    {
        using var formulario = new FrmFlota();
        formulario.ShowDialog();
    }

    private void btnClientes_Click(object sender, EventArgs e)
    {
        using var formulario = new FrmClientes();
        formulario.ShowDialog();
    }

    private void btnReservas_Click(object sender, EventArgs e)
    {
        using var formulario = new FrmReservas();
        formulario.ShowDialog();
    }

    private void btnReportes_Click(object sender, EventArgs e)
    {
        using var formulario = new FrmReportes();
        formulario.ShowDialog();
    }

    private void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        Close();
    }
}
