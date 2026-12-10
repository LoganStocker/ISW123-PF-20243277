namespace RentaVehiculos.Presentacion;

partial class FrmClientes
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
        dgvClientes = new DataGridView();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblCedula = new Label();
        txtCedula = new TextBox();
        lblLicencia = new Label();
        txtLicencia = new TextBox();
        lblVencCedula = new Label();
        dtpVencCedula = new DateTimePicker();
        lblVencLicencia = new Label();
        dtpVencLicencia = new DateTimePicker();
        btnAgregar = new Button();
        btnEditar = new Button();
        btnInactivar = new Button();
        btnReactivar = new Button();
        btnLimpiar = new Button();
        txtBuscar = new TextBox();
        btnBuscar = new Button();
        chkVerInactivos = new CheckBox();
        ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
        SuspendLayout();
        //
        // dgvClientes
        //
        dgvClientes.AllowUserToAddRows = false;
        dgvClientes.AllowUserToDeleteRows = false;
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClientes.Location = new Point(12, 12);
        dgvClientes.MultiSelect = false;
        dgvClientes.Name = "dgvClientes";
        dgvClientes.ReadOnly = true;
        dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvClientes.Size = new Size(736, 220);
        dgvClientes.TabIndex = 0;
        this.dgvClientes.SelectionChanged += new EventHandler(this.dgvClientes_SelectionChanged);
        //
        // lblNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(12, 248);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(51, 15);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombre";
        //
        // txtNombre
        //
        txtNombre.Location = new Point(140, 245);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(220, 23);
        txtNombre.TabIndex = 2;
        //
        // lblCedula
        //
        lblCedula.AutoSize = true;
        lblCedula.Location = new Point(12, 278);
        lblCedula.Name = "lblCedula";
        lblCedula.Size = new Size(44, 15);
        lblCedula.TabIndex = 3;
        lblCedula.Text = "Cedula";
        //
        // txtCedula
        //
        txtCedula.Location = new Point(140, 275);
        txtCedula.Name = "txtCedula";
        txtCedula.Size = new Size(220, 23);
        txtCedula.TabIndex = 4;
        //
        // lblLicencia
        //
        lblLicencia.AutoSize = true;
        lblLicencia.Location = new Point(12, 308);
        lblLicencia.Name = "lblLicencia";
        lblLicencia.Size = new Size(49, 15);
        lblLicencia.TabIndex = 5;
        lblLicencia.Text = "Licencia";
        //
        // txtLicencia
        //
        txtLicencia.Location = new Point(140, 305);
        txtLicencia.Name = "txtLicencia";
        txtLicencia.Size = new Size(220, 23);
        txtLicencia.TabIndex = 6;
        //
        // lblVencCedula
        //
        lblVencCedula.AutoSize = true;
        lblVencCedula.Location = new Point(390, 248);
        lblVencCedula.Name = "lblVencCedula";
        lblVencCedula.Size = new Size(145, 15);
        lblVencCedula.TabIndex = 7;
        lblVencCedula.Text = "Vencimiento de la cedula";
        //
        // dtpVencCedula
        //
        dtpVencCedula.Format = DateTimePickerFormat.Short;
        dtpVencCedula.Location = new Point(560, 245);
        dtpVencCedula.Name = "dtpVencCedula";
        dtpVencCedula.Size = new Size(188, 23);
        dtpVencCedula.TabIndex = 8;
        //
        // lblVencLicencia
        //
        lblVencLicencia.AutoSize = true;
        lblVencLicencia.Location = new Point(390, 278);
        lblVencLicencia.Name = "lblVencLicencia";
        lblVencLicencia.Size = new Size(150, 15);
        lblVencLicencia.TabIndex = 9;
        lblVencLicencia.Text = "Vencimiento de la licencia";
        //
        // dtpVencLicencia
        //
        dtpVencLicencia.Format = DateTimePickerFormat.Short;
        dtpVencLicencia.Location = new Point(560, 275);
        dtpVencLicencia.Name = "dtpVencLicencia";
        dtpVencLicencia.Size = new Size(188, 23);
        dtpVencLicencia.TabIndex = 10;
        //
        // btnAgregar
        //
        btnAgregar.Location = new Point(12, 345);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(136, 30);
        btnAgregar.TabIndex = 11;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = true;
        this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click);
        //
        // btnEditar
        //
        btnEditar.Location = new Point(162, 345);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(136, 30);
        btnEditar.TabIndex = 12;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = true;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnInactivar
        //
        btnInactivar.Location = new Point(312, 345);
        btnInactivar.Name = "btnInactivar";
        btnInactivar.Size = new Size(136, 30);
        btnInactivar.TabIndex = 13;
        btnInactivar.Text = "Inactivar";
        btnInactivar.UseVisualStyleBackColor = true;
        this.btnInactivar.Click += new EventHandler(this.btnInactivar_Click);
        //
        // btnReactivar
        //
        btnReactivar.Enabled = false;
        btnReactivar.Location = new Point(462, 345);
        btnReactivar.Name = "btnReactivar";
        btnReactivar.Size = new Size(136, 30);
        btnReactivar.TabIndex = 14;
        btnReactivar.Text = "Reactivar";
        btnReactivar.UseVisualStyleBackColor = true;
        this.btnReactivar.Click += new EventHandler(this.btnReactivar_Click);
        //
        // btnLimpiar
        //
        btnLimpiar.Location = new Point(612, 345);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(136, 30);
        btnLimpiar.TabIndex = 15;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // txtBuscar
        //
        txtBuscar.Location = new Point(12, 393);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(286, 23);
        txtBuscar.TabIndex = 16;
        //
        // btnBuscar
        //
        btnBuscar.Location = new Point(312, 390);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(136, 30);
        btnBuscar.TabIndex = 17;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        this.btnBuscar.Click += new EventHandler(this.btnBuscar_Click);
        //
        // chkVerInactivos
        //
        chkVerInactivos.AutoSize = true;
        chkVerInactivos.Location = new Point(612, 395);
        chkVerInactivos.Name = "chkVerInactivos";
        chkVerInactivos.Size = new Size(92, 19);
        chkVerInactivos.TabIndex = 18;
        chkVerInactivos.Text = "Ver inactivos";
        chkVerInactivos.UseVisualStyleBackColor = true;
        this.chkVerInactivos.CheckedChanged += new EventHandler(this.chkVerInactivos_CheckedChanged);
        //
        // FrmClientes
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 435);
        Controls.Add(dgvClientes);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(lblCedula);
        Controls.Add(txtCedula);
        Controls.Add(lblLicencia);
        Controls.Add(txtLicencia);
        Controls.Add(lblVencCedula);
        Controls.Add(dtpVencCedula);
        Controls.Add(lblVencLicencia);
        Controls.Add(dtpVencLicencia);
        Controls.Add(btnAgregar);
        Controls.Add(btnEditar);
        Controls.Add(btnInactivar);
        Controls.Add(btnReactivar);
        Controls.Add(btnLimpiar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(chkVerInactivos);
        Name = "FrmClientes";
        Text = "Renta de Vehiculos - Clientes";
        this.Load += new EventHandler(this.FrmClientes_Load);
        ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvClientes;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblCedula;
    private TextBox txtCedula;
    private Label lblLicencia;
    private TextBox txtLicencia;
    private Label lblVencCedula;
    private DateTimePicker dtpVencCedula;
    private Label lblVencLicencia;
    private DateTimePicker dtpVencLicencia;
    private Button btnAgregar;
    private Button btnEditar;
    private Button btnInactivar;
    private Button btnReactivar;
    private Button btnLimpiar;
    private TextBox txtBuscar;
    private Button btnBuscar;
    private CheckBox chkVerInactivos;
}
