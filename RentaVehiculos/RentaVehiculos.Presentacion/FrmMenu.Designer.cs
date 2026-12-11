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
        btnFlota.Location = new Point(40, 30);
        btnFlota.Name = "btnFlota";
        btnFlota.Size = new Size(220, 35);
        btnFlota.TabIndex = 0;
        btnFlota.Text = "Flota";
        btnFlota.UseVisualStyleBackColor = true;
        this.btnFlota.Click += new EventHandler(this.btnFlota_Click);
        //
        // btnClientes
        //
        btnClientes.Location = new Point(40, 80);
        btnClientes.Name = "btnClientes";
        btnClientes.Size = new Size(220, 35);
        btnClientes.TabIndex = 1;
        btnClientes.Text = "Clientes";
        btnClientes.UseVisualStyleBackColor = true;
        this.btnClientes.Click += new EventHandler(this.btnClientes_Click);
        //
        // btnReservas
        //
        btnReservas.Location = new Point(40, 130);
        btnReservas.Name = "btnReservas";
        btnReservas.Size = new Size(220, 35);
        btnReservas.TabIndex = 2;
        btnReservas.Text = "Reservas";
        btnReservas.UseVisualStyleBackColor = true;
        this.btnReservas.Click += new EventHandler(this.btnReservas_Click);
        //
        // btnReportes
        //
        btnReportes.Location = new Point(40, 180);
        btnReportes.Name = "btnReportes";
        btnReportes.Size = new Size(220, 35);
        btnReportes.TabIndex = 3;
        btnReportes.Text = "Reportes";
        btnReportes.UseVisualStyleBackColor = true;
        this.btnReportes.Click += new EventHandler(this.btnReportes_Click);
        //
        // btnCerrarSesion
        //
        btnCerrarSesion.Location = new Point(40, 240);
        btnCerrarSesion.Name = "btnCerrarSesion";
        btnCerrarSesion.Size = new Size(220, 35);
        btnCerrarSesion.TabIndex = 4;
        btnCerrarSesion.Text = "Cerrar sesion";
        btnCerrarSesion.UseVisualStyleBackColor = true;
        this.btnCerrarSesion.Click += new EventHandler(this.btnCerrarSesion_Click);
        //
        // FrmMenu
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(300, 305);
        Controls.Add(btnFlota);
        Controls.Add(btnClientes);
        Controls.Add(btnReservas);
        Controls.Add(btnReportes);
        Controls.Add(btnCerrarSesion);
        Name = "FrmMenu";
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
