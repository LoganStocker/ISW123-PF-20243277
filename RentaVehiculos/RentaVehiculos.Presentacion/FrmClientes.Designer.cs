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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
        dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvClientes.BackgroundColor = Color.White;
        dataGridViewCellStyle1.BackColor = Color.LightBlue;
        dataGridViewCellStyle1.ForeColor = Color.Black;
        dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClientes.EnableHeadersVisualStyles = false;
        dgvClientes.Location = new Point(20, 235);
        dgvClientes.MultiSelect = false;
        dgvClientes.Name = "dgvClientes";
        dgvClientes.ReadOnly = true;
        dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvClientes.Size = new Size(1160, 495);
        dgvClientes.TabIndex = 0;
        this.dgvClientes.SelectionChanged += new EventHandler(this.dgvClientes_SelectionChanged);
        //
        // lblNombre
        //
        lblNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNombre.AutoSize = true;
        lblNombre.BackColor = Color.Transparent;
        lblNombre.ForeColor = Color.Black;
        lblNombre.Location = new Point(20, 24);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(51, 15);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombre";
        //
        // txtNombre
        //
        txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtNombre.BackColor = Color.White;
        txtNombre.Location = new Point(150, 20);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(300, 23);
        txtNombre.TabIndex = 2;
        //
        // lblCedula
        //
        lblCedula.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCedula.AutoSize = true;
        lblCedula.BackColor = Color.Transparent;
        lblCedula.ForeColor = Color.Black;
        lblCedula.Location = new Point(20, 59);
        lblCedula.Name = "lblCedula";
        lblCedula.Size = new Size(44, 15);
        lblCedula.TabIndex = 3;
        lblCedula.Text = "Cedula";
        //
        // txtCedula
        //
        txtCedula.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtCedula.BackColor = Color.White;
        txtCedula.Location = new Point(150, 55);
        txtCedula.Name = "txtCedula";
        txtCedula.Size = new Size(300, 23);
        txtCedula.TabIndex = 4;
        //
        // lblLicencia
        //
        lblLicencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLicencia.AutoSize = true;
        lblLicencia.BackColor = Color.Transparent;
        lblLicencia.ForeColor = Color.Black;
        lblLicencia.Location = new Point(20, 94);
        lblLicencia.Name = "lblLicencia";
        lblLicencia.Size = new Size(49, 15);
        lblLicencia.TabIndex = 5;
        lblLicencia.Text = "Licencia";
        //
        // txtLicencia
        //
        txtLicencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtLicencia.BackColor = Color.White;
        txtLicencia.Location = new Point(150, 90);
        txtLicencia.Name = "txtLicencia";
        txtLicencia.Size = new Size(300, 23);
        txtLicencia.TabIndex = 6;
        //
        // lblVencCedula
        //
        lblVencCedula.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblVencCedula.AutoSize = true;
        lblVencCedula.BackColor = Color.Transparent;
        lblVencCedula.ForeColor = Color.Black;
        lblVencCedula.Location = new Point(500, 24);
        lblVencCedula.Name = "lblVencCedula";
        lblVencCedula.Size = new Size(145, 15);
        lblVencCedula.TabIndex = 7;
        lblVencCedula.Text = "Vencimiento de la cedula";
        //
        // dtpVencCedula
        //
        dtpVencCedula.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpVencCedula.BackColor = Color.White;
        dtpVencCedula.Format = DateTimePickerFormat.Short;
        dtpVencCedula.Location = new Point(680, 20);
        dtpVencCedula.Name = "dtpVencCedula";
        dtpVencCedula.Size = new Size(270, 23);
        dtpVencCedula.TabIndex = 8;
        //
        // lblVencLicencia
        //
        lblVencLicencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblVencLicencia.AutoSize = true;
        lblVencLicencia.BackColor = Color.Transparent;
        lblVencLicencia.ForeColor = Color.Black;
        lblVencLicencia.Location = new Point(500, 59);
        lblVencLicencia.Name = "lblVencLicencia";
        lblVencLicencia.Size = new Size(150, 15);
        lblVencLicencia.TabIndex = 9;
        lblVencLicencia.Text = "Vencimiento de la licencia";
        //
        // dtpVencLicencia
        //
        dtpVencLicencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpVencLicencia.BackColor = Color.White;
        dtpVencLicencia.Format = DateTimePickerFormat.Short;
        dtpVencLicencia.Location = new Point(680, 55);
        dtpVencLicencia.Name = "dtpVencLicencia";
        dtpVencLicencia.Size = new Size(270, 23);
        dtpVencLicencia.TabIndex = 10;
        //
        // btnAgregar
        //
        btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAgregar.BackColor = Color.LightBlue;
        btnAgregar.FlatStyle = FlatStyle.Flat;
        btnAgregar.ForeColor = Color.Black;
        btnAgregar.Location = new Point(20, 135);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(160, 32);
        btnAgregar.TabIndex = 11;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = false;
        this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click);
        //
        // btnEditar
        //
        btnEditar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnEditar.BackColor = Color.LightBlue;
        btnEditar.FlatStyle = FlatStyle.Flat;
        btnEditar.ForeColor = Color.Black;
        btnEditar.Location = new Point(195, 135);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(160, 32);
        btnEditar.TabIndex = 12;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = false;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnInactivar
        //
        btnInactivar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnInactivar.BackColor = Color.LightBlue;
        btnInactivar.FlatStyle = FlatStyle.Flat;
        btnInactivar.ForeColor = Color.Black;
        btnInactivar.Location = new Point(370, 135);
        btnInactivar.Name = "btnInactivar";
        btnInactivar.Size = new Size(160, 32);
        btnInactivar.TabIndex = 13;
        btnInactivar.Text = "Inactivar";
        btnInactivar.UseVisualStyleBackColor = false;
        this.btnInactivar.Click += new EventHandler(this.btnInactivar_Click);
        //
        // btnReactivar
        //
        btnReactivar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnReactivar.BackColor = Color.LightBlue;
        btnReactivar.Enabled = false;
        btnReactivar.FlatStyle = FlatStyle.Flat;
        btnReactivar.ForeColor = Color.Black;
        btnReactivar.Location = new Point(545, 135);
        btnReactivar.Name = "btnReactivar";
        btnReactivar.Size = new Size(160, 32);
        btnReactivar.TabIndex = 14;
        btnReactivar.Text = "Reactivar";
        btnReactivar.UseVisualStyleBackColor = false;
        this.btnReactivar.Click += new EventHandler(this.btnReactivar_Click);
        //
        // btnLimpiar
        //
        btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLimpiar.BackColor = Color.LightBlue;
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.ForeColor = Color.Black;
        btnLimpiar.Location = new Point(720, 135);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(160, 32);
        btnLimpiar.TabIndex = 15;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // txtBuscar
        //
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtBuscar.BackColor = Color.White;
        txtBuscar.Location = new Point(20, 190);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(335, 23);
        txtBuscar.TabIndex = 16;
        //
        // btnBuscar
        //
        btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBuscar.BackColor = Color.LightBlue;
        btnBuscar.FlatStyle = FlatStyle.Flat;
        btnBuscar.ForeColor = Color.Black;
        btnBuscar.Location = new Point(370, 185);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(160, 32);
        btnBuscar.TabIndex = 17;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = false;
        this.btnBuscar.Click += new EventHandler(this.btnBuscar_Click);
        //
        // chkVerInactivos
        //
        chkVerInactivos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkVerInactivos.AutoSize = true;
        chkVerInactivos.BackColor = Color.Transparent;
        chkVerInactivos.ForeColor = Color.Black;
        chkVerInactivos.Location = new Point(545, 192);
        chkVerInactivos.Name = "chkVerInactivos";
        chkVerInactivos.Size = new Size(92, 19);
        chkVerInactivos.TabIndex = 18;
        chkVerInactivos.Text = "Ver inactivos";
        chkVerInactivos.UseVisualStyleBackColor = false;
        this.chkVerInactivos.CheckedChanged += new EventHandler(this.chkVerInactivos_CheckedChanged);
        //
        // FrmClientes
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1200, 750);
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
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmClientes";
        StartPosition = FormStartPosition.CenterScreen;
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
