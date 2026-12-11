namespace RentaVehiculos.Presentacion;

partial class FrmMenu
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
        btnFlota = new Button();
        btnClientes = new Button();
        btnReservas = new Button();
        btnReportes = new Button();
        btnCerrarSesion = new Button();
        SuspendLayout();
        //
        // btnFlota
        //
        btnFlota.Anchor = AnchorStyles.None;
        btnFlota.BackColor = Color.LightBlue;
        btnFlota.FlatStyle = FlatStyle.Flat;
        btnFlota.ForeColor = Color.Black;
        btnFlota.Location = new Point(250, 85);
        btnFlota.Name = "btnFlota";
        btnFlota.Size = new Size(300, 45);
        btnFlota.TabIndex = 0;
        btnFlota.Text = "Flota";
        btnFlota.UseVisualStyleBackColor = false;
        this.btnFlota.Click += new EventHandler(this.btnFlota_Click);
        //
        // btnClientes
        //
        btnClientes.Anchor = AnchorStyles.None;
        btnClientes.BackColor = Color.LightBlue;
        btnClientes.FlatStyle = FlatStyle.Flat;
        btnClientes.ForeColor = Color.Black;
        btnClientes.Location = new Point(250, 150);
        btnClientes.Name = "btnClientes";
        btnClientes.Size = new Size(300, 45);
        btnClientes.TabIndex = 1;
        btnClientes.Text = "Clientes";
        btnClientes.UseVisualStyleBackColor = false;
        this.btnClientes.Click += new EventHandler(this.btnClientes_Click);
        //
        // btnReservas
        //
        btnReservas.Anchor = AnchorStyles.None;
        btnReservas.BackColor = Color.LightBlue;
        btnReservas.FlatStyle = FlatStyle.Flat;
        btnReservas.ForeColor = Color.Black;
        btnReservas.Location = new Point(250, 215);
        btnReservas.Name = "btnReservas";
        btnReservas.Size = new Size(300, 45);
        btnReservas.TabIndex = 2;
        btnReservas.Text = "Reservas";
        btnReservas.UseVisualStyleBackColor = false;
        this.btnReservas.Click += new EventHandler(this.btnReservas_Click);
        //
        // btnReportes
        //
        btnReportes.Anchor = AnchorStyles.None;
        btnReportes.BackColor = Color.LightBlue;
        btnReportes.FlatStyle = FlatStyle.Flat;
        btnReportes.ForeColor = Color.Black;
        btnReportes.Location = new Point(250, 280);
        btnReportes.Name = "btnReportes";
        btnReportes.Size = new Size(300, 45);
        btnReportes.TabIndex = 3;
        btnReportes.Text = "Reportes";
        btnReportes.UseVisualStyleBackColor = false;
        this.btnReportes.Click += new EventHandler(this.btnReportes_Click);
        //
        // btnCerrarSesion
        //
        btnCerrarSesion.Anchor = AnchorStyles.None;
        btnCerrarSesion.BackColor = Color.LightBlue;
        btnCerrarSesion.FlatStyle = FlatStyle.Flat;
        btnCerrarSesion.ForeColor = Color.Black;
        btnCerrarSesion.Location = new Point(250, 365);
        btnCerrarSesion.Name = "btnCerrarSesion";
        btnCerrarSesion.Size = new Size(300, 45);
        btnCerrarSesion.TabIndex = 4;
        btnCerrarSesion.Text = "Cerrar sesion";
        btnCerrarSesion.UseVisualStyleBackColor = false;
        this.btnCerrarSesion.Click += new EventHandler(this.btnCerrarSesion_Click);
        //
        // FrmMenu
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(800, 500);
        Controls.Add(btnFlota);
        Controls.Add(btnClientes);
        Controls.Add(btnReservas);
        Controls.Add(btnReportes);
        Controls.Add(btnCerrarSesion);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmMenu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renta de Vehiculos - Menu";
        ResumeLayout(false);
    }

    #endregion

    private Button btnFlota;
    private Button btnClientes;
    private Button btnReservas;
    private Button btnReportes;
    private Button btnCerrarSesion;
}
