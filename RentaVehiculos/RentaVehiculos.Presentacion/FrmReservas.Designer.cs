namespace RentaVehiculos.Presentacion;

partial class FrmReservas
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
        dgvReservas = new DataGridView();
        lblVehiculo = new Label();
        cmbVehiculo = new ComboBox();
        lblCliente = new Label();
        cmbCliente = new ComboBox();
        lblDias = new Label();
        txtDias = new TextBox();
        btnCrear = new Button();
        btnEditar = new Button();
        btnCancelar = new Button();
        btnDevolver = new Button();
        btnLimpiar = new Button();
        lblUltimaAccion = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
        SuspendLayout();
        //
        // dgvReservas
        //
        dgvReservas.AllowUserToAddRows = false;
        dgvReservas.AllowUserToDeleteRows = false;
        dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvReservas.Location = new Point(12, 12);
        dgvReservas.MultiSelect = false;
        dgvReservas.Name = "dgvReservas";
        dgvReservas.ReadOnly = true;
        dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReservas.Size = new Size(736, 220);
        dgvReservas.TabIndex = 0;
        this.dgvReservas.SelectionChanged += new EventHandler(this.dgvReservas_SelectionChanged);
        //
        // lblVehiculo
        //
        lblVehiculo.AutoSize = true;
        lblVehiculo.Location = new Point(12, 248);
        lblVehiculo.Name = "lblVehiculo";
        lblVehiculo.Size = new Size(52, 15);
        lblVehiculo.TabIndex = 1;
        lblVehiculo.Text = "Vehiculo";
        //
        // cmbVehiculo
        //
        cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVehiculo.Location = new Point(140, 245);
        cmbVehiculo.Name = "cmbVehiculo";
        cmbVehiculo.Size = new Size(220, 23);
        cmbVehiculo.TabIndex = 2;
        //
        // lblCliente
        //
        lblCliente.AutoSize = true;
        lblCliente.Location = new Point(12, 278);
        lblCliente.Name = "lblCliente";
        lblCliente.Size = new Size(44, 15);
        lblCliente.TabIndex = 3;
        lblCliente.Text = "Cliente";
        //
        // cmbCliente
        //
        cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCliente.Location = new Point(140, 275);
        cmbCliente.Name = "cmbCliente";
        cmbCliente.Size = new Size(220, 23);
        cmbCliente.TabIndex = 4;
        //
        // lblDias
        //
        lblDias.AutoSize = true;
        lblDias.Location = new Point(12, 308);
        lblDias.Name = "lblDias";
        lblDias.Size = new Size(29, 15);
        lblDias.TabIndex = 5;
        lblDias.Text = "Dias";
        //
        // txtDias
        //
        txtDias.Location = new Point(140, 305);
        txtDias.Name = "txtDias";
        txtDias.Size = new Size(220, 23);
        txtDias.TabIndex = 6;
        //
        // btnCrear
        //
        btnCrear.Location = new Point(12, 345);
        btnCrear.Name = "btnCrear";
        btnCrear.Size = new Size(136, 30);
        btnCrear.TabIndex = 7;
        btnCrear.Text = "Crear reserva";
        btnCrear.UseVisualStyleBackColor = true;
        this.btnCrear.Click += new EventHandler(this.btnCrear_Click);
        //
        // btnEditar
        //
        btnEditar.Location = new Point(162, 345);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(136, 30);
        btnEditar.TabIndex = 8;
        btnEditar.Text = "Editar dias";
        btnEditar.UseVisualStyleBackColor = true;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnCancelar
        //
        btnCancelar.Location = new Point(312, 345);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(136, 30);
        btnCancelar.TabIndex = 9;
        btnCancelar.Text = "Cancelar reserva";
        btnCancelar.UseVisualStyleBackColor = true;
        this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
        //
        // btnDevolver
        //
        btnDevolver.Location = new Point(462, 345);
        btnDevolver.Name = "btnDevolver";
        btnDevolver.Size = new Size(136, 30);
        btnDevolver.TabIndex = 10;
        btnDevolver.Text = "Registrar devolucion";
        btnDevolver.UseVisualStyleBackColor = true;
        this.btnDevolver.Click += new EventHandler(this.btnDevolver_Click);
        //
        // btnLimpiar
        //
        btnLimpiar.Location = new Point(612, 345);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(136, 30);
        btnLimpiar.TabIndex = 11;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // lblUltimaAccion
        //
        lblUltimaAccion.AutoSize = true;
        lblUltimaAccion.Location = new Point(12, 395);
        lblUltimaAccion.Name = "lblUltimaAccion";
        lblUltimaAccion.Size = new Size(0, 15);
        lblUltimaAccion.TabIndex = 12;
        lblUltimaAccion.Text = "";
        //
        // FrmReservas
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 425);
        Controls.Add(dgvReservas);
        Controls.Add(lblVehiculo);
        Controls.Add(cmbVehiculo);
        Controls.Add(lblCliente);
        Controls.Add(cmbCliente);
        Controls.Add(lblDias);
        Controls.Add(txtDias);
        Controls.Add(btnCrear);
        Controls.Add(btnEditar);
        Controls.Add(btnCancelar);
        Controls.Add(btnDevolver);
        Controls.Add(btnLimpiar);
        Controls.Add(lblUltimaAccion);
        Name = "FrmReservas";
        Text = "Renta de Vehiculos - Reservas";
        this.Load += new EventHandler(this.FrmReservas_Load);
        ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvReservas;
    private Label lblVehiculo;
    private ComboBox cmbVehiculo;
    private Label lblCliente;
    private ComboBox cmbCliente;
    private Label lblDias;
    private TextBox txtDias;
    private Button btnCrear;
    private Button btnEditar;
    private Button btnCancelar;
    private Button btnDevolver;
    private Button btnLimpiar;
    private Label lblUltimaAccion;
}
