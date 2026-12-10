namespace RentaVehiculos.Presentacion;

partial class FrmFlota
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
        dgvVehiculos = new DataGridView();
        lblTipo = new Label();
        cmbTipo = new ComboBox();
        lblPlaca = new Label();
        txtPlaca = new TextBox();
        lblMarca = new Label();
        txtMarca = new TextBox();
        lblModelo = new Label();
        txtModelo = new TextBox();
        lblPrecio = new Label();
        txtPrecio = new TextBox();
        lblCaballos = new Label();
        txtCaballos = new TextBox();
        chkTiene4x4 = new CheckBox();
        lblEstado = new Label();
        cmbEstado = new ComboBox();
        btnAgregar = new Button();
        btnEditar = new Button();
        btnCambiarEstado = new Button();
        btnInactivar = new Button();
        btnLimpiar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
        SuspendLayout();
        //
        // dgvVehiculos
        //
        dgvVehiculos.AllowUserToAddRows = false;
        dgvVehiculos.AllowUserToDeleteRows = false;
        dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvVehiculos.Location = new Point(12, 12);
        dgvVehiculos.MultiSelect = false;
        dgvVehiculos.Name = "dgvVehiculos";
        dgvVehiculos.ReadOnly = true;
        dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvVehiculos.Size = new Size(736, 220);
        dgvVehiculos.TabIndex = 0;
        this.dgvVehiculos.SelectionChanged += new EventHandler(this.dgvVehiculos_SelectionChanged);
        //
        // lblTipo
        //
        lblTipo.AutoSize = true;
        lblTipo.Location = new Point(12, 248);
        lblTipo.Name = "lblTipo";
        lblTipo.Size = new Size(30, 15);
        lblTipo.TabIndex = 1;
        lblTipo.Text = "Tipo";
        //
        // cmbTipo
        //
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Items.AddRange(new object[] { "Auto deportivo", "Jeepeta" });
        cmbTipo.Location = new Point(140, 245);
        cmbTipo.Name = "cmbTipo";
        cmbTipo.Size = new Size(220, 23);
        cmbTipo.TabIndex = 2;
        this.cmbTipo.SelectedIndexChanged += new EventHandler(this.cmbTipo_SelectedIndexChanged);
        //
        // lblPlaca
        //
        lblPlaca.AutoSize = true;
        lblPlaca.Location = new Point(12, 278);
        lblPlaca.Name = "lblPlaca";
        lblPlaca.Size = new Size(35, 15);
        lblPlaca.TabIndex = 3;
        lblPlaca.Text = "Placa";
        //
        // txtPlaca
        //
        txtPlaca.Location = new Point(140, 275);
        txtPlaca.Name = "txtPlaca";
        txtPlaca.Size = new Size(220, 23);
        txtPlaca.TabIndex = 4;
        //
        // lblMarca
        //
        lblMarca.AutoSize = true;
        lblMarca.Location = new Point(12, 308);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(40, 15);
        lblMarca.TabIndex = 5;
        lblMarca.Text = "Marca";
        //
        // txtMarca
        //
        txtMarca.Location = new Point(140, 305);
        txtMarca.Name = "txtMarca";
        txtMarca.Size = new Size(220, 23);
        txtMarca.TabIndex = 6;
        //
        // lblModelo
        //
        lblModelo.AutoSize = true;
        lblModelo.Location = new Point(12, 338);
        lblModelo.Name = "lblModelo";
        lblModelo.Size = new Size(48, 15);
        lblModelo.TabIndex = 7;
        lblModelo.Text = "Modelo";
        //
        // txtModelo
        //
        txtModelo.Location = new Point(140, 335);
        txtModelo.Name = "txtModelo";
        txtModelo.Size = new Size(220, 23);
        txtModelo.TabIndex = 8;
        //
        // lblPrecio
        //
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(390, 248);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(84, 15);
        lblPrecio.TabIndex = 9;
        lblPrecio.Text = "Precio por dia";
        //
        // txtPrecio
        //
        txtPrecio.Location = new Point(528, 245);
        txtPrecio.Name = "txtPrecio";
        txtPrecio.Size = new Size(220, 23);
        txtPrecio.TabIndex = 10;
        //
        // lblCaballos
        //
        lblCaballos.AutoSize = true;
        lblCaballos.Location = new Point(390, 278);
        lblCaballos.Name = "lblCaballos";
        lblCaballos.Size = new Size(110, 15);
        lblCaballos.TabIndex = 11;
        lblCaballos.Text = "Caballos de fuerza";
        //
        // txtCaballos
        //
        txtCaballos.Location = new Point(528, 275);
        txtCaballos.Name = "txtCaballos";
        txtCaballos.Size = new Size(220, 23);
        txtCaballos.TabIndex = 12;
        //
        // chkTiene4x4
        //
        chkTiene4x4.AutoSize = true;
        chkTiene4x4.Location = new Point(528, 307);
        chkTiene4x4.Name = "chkTiene4x4";
        chkTiene4x4.Size = new Size(76, 19);
        chkTiene4x4.TabIndex = 13;
        chkTiene4x4.Text = "Tiene 4x4";
        chkTiene4x4.UseVisualStyleBackColor = true;
        //
        // lblEstado
        //
        lblEstado.AutoSize = true;
        lblEstado.Location = new Point(390, 338);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(42, 15);
        lblEstado.TabIndex = 14;
        lblEstado.Text = "Estado";
        //
        // cmbEstado
        //
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Items.AddRange(new object[] { "Disponible", "Mantenimiento" });
        cmbEstado.Location = new Point(528, 335);
        cmbEstado.Name = "cmbEstado";
        cmbEstado.Size = new Size(220, 23);
        cmbEstado.TabIndex = 15;
        //
        // btnAgregar
        //
        btnAgregar.Location = new Point(12, 380);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(136, 30);
        btnAgregar.TabIndex = 16;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = true;
        this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click);
        //
        // btnEditar
        //
        btnEditar.Location = new Point(162, 380);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(136, 30);
        btnEditar.TabIndex = 17;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = true;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnCambiarEstado
        //
        btnCambiarEstado.Location = new Point(312, 380);
        btnCambiarEstado.Name = "btnCambiarEstado";
        btnCambiarEstado.Size = new Size(136, 30);
        btnCambiarEstado.TabIndex = 18;
        btnCambiarEstado.Text = "Cambiar estado";
        btnCambiarEstado.UseVisualStyleBackColor = true;
        this.btnCambiarEstado.Click += new EventHandler(this.btnCambiarEstado_Click);
        //
        // btnInactivar
        //
        btnInactivar.Location = new Point(462, 380);
        btnInactivar.Name = "btnInactivar";
        btnInactivar.Size = new Size(136, 30);
        btnInactivar.TabIndex = 19;
        btnInactivar.Text = "Inactivar";
        btnInactivar.UseVisualStyleBackColor = true;
        this.btnInactivar.Click += new EventHandler(this.btnInactivar_Click);
        //
        // btnLimpiar
        //
        btnLimpiar.Location = new Point(612, 380);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(136, 30);
        btnLimpiar.TabIndex = 20;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // FrmFlota
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 425);
        Controls.Add(dgvVehiculos);
        Controls.Add(lblTipo);
        Controls.Add(cmbTipo);
        Controls.Add(lblPlaca);
        Controls.Add(txtPlaca);
        Controls.Add(lblMarca);
        Controls.Add(txtMarca);
        Controls.Add(lblModelo);
        Controls.Add(txtModelo);
        Controls.Add(lblPrecio);
        Controls.Add(txtPrecio);
        Controls.Add(lblCaballos);
        Controls.Add(txtCaballos);
        Controls.Add(chkTiene4x4);
        Controls.Add(lblEstado);
        Controls.Add(cmbEstado);
        Controls.Add(btnAgregar);
        Controls.Add(btnEditar);
        Controls.Add(btnCambiarEstado);
        Controls.Add(btnInactivar);
        Controls.Add(btnLimpiar);
        Name = "FrmFlota";
        Text = "Renta de Vehiculos - Flota";
        this.Load += new EventHandler(this.FrmFlota_Load);
        ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvVehiculos;
    private Label lblTipo;
    private ComboBox cmbTipo;
    private Label lblPlaca;
    private TextBox txtPlaca;
    private Label lblMarca;
    private TextBox txtMarca;
    private Label lblModelo;
    private TextBox txtModelo;
    private Label lblPrecio;
    private TextBox txtPrecio;
    private Label lblCaballos;
    private TextBox txtCaballos;
    private CheckBox chkTiene4x4;
    private Label lblEstado;
    private ComboBox cmbEstado;
    private Button btnAgregar;
    private Button btnEditar;
    private Button btnCambiarEstado;
    private Button btnInactivar;
    private Button btnLimpiar;
}
