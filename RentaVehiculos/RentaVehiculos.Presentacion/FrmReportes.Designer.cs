namespace RentaVehiculos.Presentacion;

partial class FrmReportes
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        btnReporteFlota = new Button();
        lblEstado = new Label();
        cmbEstado = new ComboBox();
        btnReporteReservas = new Button();
        btnReporteAsync = new Button();
        btnResumenEstados = new Button();
        btnCancelarReporte = new Button();
        txtResultado = new TextBox();
        SuspendLayout();
        //
        // lblBuscar
        //
        lblBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBuscar.AutoSize = true;
        lblBuscar.BackColor = Color.Transparent;
        lblBuscar.ForeColor = Color.Black;
        lblBuscar.Location = new Point(20, 24);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(238, 15);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar vehiculo por placa, marca o modelo";
        //
        // txtBuscar
        //
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtBuscar.BackColor = Color.White;
        txtBuscar.Location = new Point(280, 20);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(320, 23);
        txtBuscar.TabIndex = 1;
        //
        // btnReporteFlota
        //
        btnReporteFlota.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnReporteFlota.BackColor = Color.LightBlue;
        btnReporteFlota.FlatStyle = FlatStyle.Flat;
        btnReporteFlota.ForeColor = Color.Black;
        btnReporteFlota.Location = new Point(620, 16);
        btnReporteFlota.Name = "btnReporteFlota";
        btnReporteFlota.Size = new Size(200, 32);
        btnReporteFlota.TabIndex = 2;
        btnReporteFlota.Text = "Reporte de flota";
        btnReporteFlota.UseVisualStyleBackColor = false;
        this.btnReporteFlota.Click += new EventHandler(this.btnReporteFlota_Click);
        //
        // lblEstado
        //
        lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEstado.AutoSize = true;
        lblEstado.BackColor = Color.Transparent;
        lblEstado.ForeColor = Color.Black;
        lblEstado.Location = new Point(20, 70);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(42, 15);
        lblEstado.TabIndex = 3;
        lblEstado.Text = "Estado";
        //
        // cmbEstado
        //
        cmbEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbEstado.BackColor = Color.White;
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Items.AddRange(new object[] { "Todas", "Activa", "Devuelta", "Cancelada" });
        cmbEstado.Location = new Point(280, 66);
        cmbEstado.Name = "cmbEstado";
        cmbEstado.Size = new Size(320, 23);
        cmbEstado.TabIndex = 4;
        cmbEstado.SelectedIndex = 0;
        //
        // btnReporteReservas
        //
        btnReporteReservas.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnReporteReservas.BackColor = Color.LightBlue;
        btnReporteReservas.FlatStyle = FlatStyle.Flat;
        btnReporteReservas.ForeColor = Color.Black;
        btnReporteReservas.Location = new Point(620, 62);
        btnReporteReservas.Name = "btnReporteReservas";
        btnReporteReservas.Size = new Size(200, 32);
        btnReporteReservas.TabIndex = 5;
        btnReporteReservas.Text = "Reporte de reservas";
        btnReporteReservas.UseVisualStyleBackColor = false;
        this.btnReporteReservas.Click += new EventHandler(this.btnReporteReservas_Click);
        //
        // btnReporteAsync
        //
        btnReporteAsync.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnReporteAsync.BackColor = Color.LightBlue;
        btnReporteAsync.FlatStyle = FlatStyle.Flat;
        btnReporteAsync.ForeColor = Color.Black;
        btnReporteAsync.Location = new Point(840, 62);
        btnReporteAsync.Name = "btnReporteAsync";
        btnReporteAsync.Size = new Size(240, 32);
        btnReporteAsync.TabIndex = 6;
        btnReporteAsync.Text = "Reporte de reservas (asincrono)";
        btnReporteAsync.UseVisualStyleBackColor = false;
        this.btnReporteAsync.Click += new EventHandler(this.btnReporteAsync_Click);
        //
        // btnResumenEstados
        //
        btnResumenEstados.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnResumenEstados.BackColor = Color.LightBlue;
        btnResumenEstados.FlatStyle = FlatStyle.Flat;
        btnResumenEstados.ForeColor = Color.Black;
        btnResumenEstados.Location = new Point(620, 108);
        btnResumenEstados.Name = "btnResumenEstados";
        btnResumenEstados.Size = new Size(200, 32);
        btnResumenEstados.TabIndex = 7;
        btnResumenEstados.Text = "Resumen por estado";
        btnResumenEstados.UseVisualStyleBackColor = false;
        this.btnResumenEstados.Click += new EventHandler(this.btnResumenEstados_Click);
        //
        // btnCancelarReporte
        //
        btnCancelarReporte.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCancelarReporte.BackColor = Color.LightBlue;
        btnCancelarReporte.Enabled = false;
        btnCancelarReporte.FlatStyle = FlatStyle.Flat;
        btnCancelarReporte.ForeColor = Color.Black;
        btnCancelarReporte.Location = new Point(840, 108);
        btnCancelarReporte.Name = "btnCancelarReporte";
        btnCancelarReporte.Size = new Size(240, 32);
        btnCancelarReporte.TabIndex = 8;
        btnCancelarReporte.Text = "Cancelar reporte";
        btnCancelarReporte.UseVisualStyleBackColor = false;
        this.btnCancelarReporte.Click += new EventHandler(this.btnCancelarReporte_Click);
        //
        // txtResultado
        //
        txtResultado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtResultado.BackColor = Color.White;
        txtResultado.ForeColor = Color.Black;
        txtResultado.Location = new Point(20, 160);
        txtResultado.Multiline = true;
        txtResultado.Name = "txtResultado";
        txtResultado.ReadOnly = true;
        txtResultado.ScrollBars = ScrollBars.Vertical;
        txtResultado.Size = new Size(1060, 520);
        txtResultado.TabIndex = 9;
        txtResultado.WordWrap = false;
        //
        // FrmReportes
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1100, 700);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnReporteFlota);
        Controls.Add(lblEstado);
        Controls.Add(cmbEstado);
        Controls.Add(btnReporteReservas);
        Controls.Add(btnReporteAsync);
        Controls.Add(btnResumenEstados);
        Controls.Add(btnCancelarReporte);
        Controls.Add(txtResultado);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmReportes";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renta de Vehiculos - Reportes";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblBuscar;
    private TextBox txtBuscar;
    private Button btnReporteFlota;
    private Label lblEstado;
    private ComboBox cmbEstado;
    private Button btnReporteReservas;
    private Button btnReporteAsync;
    private Button btnResumenEstados;
    private Button btnCancelarReporte;
    private TextBox txtResultado;
}
