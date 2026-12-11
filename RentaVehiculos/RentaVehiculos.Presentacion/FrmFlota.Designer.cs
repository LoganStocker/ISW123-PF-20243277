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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
        dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvVehiculos.BackgroundColor = Color.White;
        dataGridViewCellStyle1.BackColor = Color.LightBlue;
        dataGridViewCellStyle1.ForeColor = Color.Black;
        dgvVehiculos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvVehiculos.EnableHeadersVisualStyles = false;
        dgvVehiculos.Location = new Point(20, 220);
        dgvVehiculos.MultiSelect = false;
        dgvVehiculos.Name = "dgvVehiculos";
        dgvVehiculos.ReadOnly = true;
        dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvVehiculos.Size = new Size(1160, 510);
        dgvVehiculos.TabIndex = 0;
        this.dgvVehiculos.SelectionChanged += new EventHandler(this.dgvVehiculos_SelectionChanged);
        //
        // lblTipo
        //
        lblTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTipo.AutoSize = true;
        lblTipo.BackColor = Color.Transparent;
        lblTipo.ForeColor = Color.Black;
        lblTipo.Location = new Point(20, 24);
        lblTipo.Name = "lblTipo";
        lblTipo.Size = new Size(30, 15);
        lblTipo.TabIndex = 1;
        lblTipo.Text = "Tipo";
        //
        // cmbTipo
        //
        cmbTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbTipo.BackColor = Color.White;
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Items.AddRange(new object[] { "Auto deportivo", "Jeepeta" });
        cmbTipo.Location = new Point(150, 20);
        cmbTipo.Name = "cmbTipo";
        cmbTipo.Size = new Size(300, 23);
        cmbTipo.TabIndex = 2;
        this.cmbTipo.SelectedIndexChanged += new EventHandler(this.cmbTipo_SelectedIndexChanged);
        //
        // lblPlaca
        //
        lblPlaca.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPlaca.AutoSize = true;
        lblPlaca.BackColor = Color.Transparent;
        lblPlaca.ForeColor = Color.Black;
        lblPlaca.Location = new Point(20, 59);
        lblPlaca.Name = "lblPlaca";
        lblPlaca.Size = new Size(35, 15);
        lblPlaca.TabIndex = 3;
        lblPlaca.Text = "Placa";
        //
        // txtPlaca
        //
        txtPlaca.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtPlaca.BackColor = Color.White;
        txtPlaca.Location = new Point(150, 55);
        txtPlaca.Name = "txtPlaca";
        txtPlaca.Size = new Size(300, 23);
        txtPlaca.TabIndex = 4;
        //
        // lblMarca
        //
        lblMarca.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMarca.AutoSize = true;
        lblMarca.BackColor = Color.Transparent;
        lblMarca.ForeColor = Color.Black;
        lblMarca.Location = new Point(20, 94);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(40, 15);
        lblMarca.TabIndex = 5;
        lblMarca.Text = "Marca";
        //
        // txtMarca
        //
        txtMarca.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtMarca.BackColor = Color.White;
        txtMarca.Location = new Point(150, 90);
        txtMarca.Name = "txtMarca";
        txtMarca.Size = new Size(300, 23);
        txtMarca.TabIndex = 6;
        //
        // lblModelo
        //
        lblModelo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblModelo.AutoSize = true;
        lblModelo.BackColor = Color.Transparent;
        lblModelo.ForeColor = Color.Black;
        lblModelo.Location = new Point(20, 129);
        lblModelo.Name = "lblModelo";
        lblModelo.Size = new Size(48, 15);
        lblModelo.TabIndex = 7;
        lblModelo.Text = "Modelo";
        //
        // txtModelo
        //
        txtModelo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtModelo.BackColor = Color.White;
        txtModelo.Location = new Point(150, 125);
        txtModelo.Name = "txtModelo";
        txtModelo.Size = new Size(300, 23);
        txtModelo.TabIndex = 8;
        //
        // lblPrecio
        //
        lblPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPrecio.AutoSize = true;
        lblPrecio.BackColor = Color.Transparent;
        lblPrecio.ForeColor = Color.Black;
        lblPrecio.Location = new Point(500, 24);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(84, 15);
        lblPrecio.TabIndex = 9;
        lblPrecio.Text = "Precio por dia";
        //
        // txtPrecio
        //
        txtPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtPrecio.BackColor = Color.White;
        txtPrecio.Location = new Point(650, 20);
        txtPrecio.Name = "txtPrecio";
        txtPrecio.Size = new Size(300, 23);
        txtPrecio.TabIndex = 10;
        //
        // lblCaballos
        //
        lblCaballos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCaballos.AutoSize = true;
        lblCaballos.BackColor = Color.Transparent;
        lblCaballos.ForeColor = Color.Black;
        lblCaballos.Location = new Point(500, 59);
        lblCaballos.Name = "lblCaballos";
        lblCaballos.Size = new Size(110, 15);
        lblCaballos.TabIndex = 11;
        lblCaballos.Text = "Caballos de fuerza";
        //
        // txtCaballos
        //
        txtCaballos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtCaballos.BackColor = Color.White;
        txtCaballos.Location = new Point(650, 55);
        txtCaballos.Name = "txtCaballos";
        txtCaballos.Size = new Size(300, 23);
        txtCaballos.TabIndex = 12;
        //
        // chkTiene4x4
        //
        chkTiene4x4.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkTiene4x4.AutoSize = true;
        chkTiene4x4.BackColor = Color.Transparent;
        chkTiene4x4.ForeColor = Color.Black;
        chkTiene4x4.Location = new Point(650, 92);
        chkTiene4x4.Name = "chkTiene4x4";
        chkTiene4x4.Size = new Size(76, 19);
        chkTiene4x4.TabIndex = 13;
        chkTiene4x4.Text = "Tiene 4x4";
        chkTiene4x4.UseVisualStyleBackColor = false;
        //
        // lblEstado
        //
        lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEstado.AutoSize = true;
        lblEstado.BackColor = Color.Transparent;
        lblEstado.ForeColor = Color.Black;
        lblEstado.Location = new Point(500, 129);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(42, 15);
        lblEstado.TabIndex = 14;
        lblEstado.Text = "Estado";
        //
        // cmbEstado
        //
        cmbEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbEstado.BackColor = Color.White;
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Items.AddRange(new object[] { "Disponible", "Mantenimiento" });
        cmbEstado.Location = new Point(650, 125);
        cmbEstado.Name = "cmbEstado";
        cmbEstado.Size = new Size(300, 23);
        cmbEstado.TabIndex = 15;
        //
        // btnAgregar
        //
        btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAgregar.BackColor = Color.LightBlue;
        btnAgregar.FlatStyle = FlatStyle.Flat;
        btnAgregar.ForeColor = Color.Black;
        btnAgregar.Location = new Point(20, 170);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(160, 32);
        btnAgregar.TabIndex = 16;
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
        btnEditar.Location = new Point(195, 170);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(160, 32);
        btnEditar.TabIndex = 17;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = false;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnCambiarEstado
        //
        btnCambiarEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCambiarEstado.BackColor = Color.LightBlue;
        btnCambiarEstado.FlatStyle = FlatStyle.Flat;
        btnCambiarEstado.ForeColor = Color.Black;
        btnCambiarEstado.Location = new Point(370, 170);
        btnCambiarEstado.Name = "btnCambiarEstado";
        btnCambiarEstado.Size = new Size(160, 32);
        btnCambiarEstado.TabIndex = 18;
        btnCambiarEstado.Text = "Cambiar estado";
        btnCambiarEstado.UseVisualStyleBackColor = false;
        this.btnCambiarEstado.Click += new EventHandler(this.btnCambiarEstado_Click);
        //
        // btnInactivar
        //
        btnInactivar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnInactivar.BackColor = Color.LightBlue;
        btnInactivar.FlatStyle = FlatStyle.Flat;
        btnInactivar.ForeColor = Color.Black;
        btnInactivar.Location = new Point(545, 170);
        btnInactivar.Name = "btnInactivar";
        btnInactivar.Size = new Size(160, 32);
        btnInactivar.TabIndex = 19;
        btnInactivar.Text = "Inactivar";
        btnInactivar.UseVisualStyleBackColor = false;
        this.btnInactivar.Click += new EventHandler(this.btnInactivar_Click);
        //
        // btnLimpiar
        //
        btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLimpiar.BackColor = Color.LightBlue;
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.ForeColor = Color.Black;
        btnLimpiar.Location = new Point(720, 170);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(160, 32);
        btnLimpiar.TabIndex = 20;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // FrmFlota
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1200, 750);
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
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmFlota";
        StartPosition = FormStartPosition.CenterScreen;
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
