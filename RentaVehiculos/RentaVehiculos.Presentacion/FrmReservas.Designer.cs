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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        dgvReservas = new DataGridView();
        colVehiculo = new DataGridViewTextBoxColumn();
        colCliente = new DataGridViewTextBoxColumn();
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
        dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReservas.BackgroundColor = Color.White;
        dataGridViewCellStyle1.BackColor = Color.LightBlue;
        dataGridViewCellStyle1.ForeColor = Color.Black;
        dgvReservas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvReservas.Columns.AddRange(new DataGridViewColumn[] { colVehiculo, colCliente });
        dgvReservas.EnableHeadersVisualStyles = false;
        dgvReservas.Location = new Point(20, 210);
        dgvReservas.MultiSelect = false;
        dgvReservas.Name = "dgvReservas";
        dgvReservas.ReadOnly = true;
        dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReservas.Size = new Size(1160, 520);
        dgvReservas.TabIndex = 0;
        this.dgvReservas.SelectionChanged += new EventHandler(this.dgvReservas_SelectionChanged);
        this.dgvReservas.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvReservas_CellFormatting);
        //
        // colVehiculo
        //
        colVehiculo.DataPropertyName = "IdVehiculo";
        colVehiculo.HeaderText = "Vehiculo";
        colVehiculo.Name = "colVehiculo";
        colVehiculo.ReadOnly = true;
        colVehiculo.Width = 220;
        //
        // colCliente
        //
        colCliente.DataPropertyName = "IdCliente";
        colCliente.HeaderText = "Cliente";
        colCliente.Name = "colCliente";
        colCliente.ReadOnly = true;
        colCliente.Width = 160;
        //
        // lblVehiculo
        //
        lblVehiculo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblVehiculo.AutoSize = true;
        lblVehiculo.BackColor = Color.Transparent;
        lblVehiculo.ForeColor = Color.Black;
        lblVehiculo.Location = new Point(20, 24);
        lblVehiculo.Name = "lblVehiculo";
        lblVehiculo.Size = new Size(52, 15);
        lblVehiculo.TabIndex = 1;
        lblVehiculo.Text = "Vehiculo";
        //
        // cmbVehiculo
        //
        cmbVehiculo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbVehiculo.BackColor = Color.White;
        cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVehiculo.FormattingEnabled = true;
        cmbVehiculo.Location = new Point(150, 20);
        cmbVehiculo.Name = "cmbVehiculo";
        cmbVehiculo.Size = new Size(300, 23);
        cmbVehiculo.TabIndex = 2;
        this.cmbVehiculo.Format += new ListControlConvertEventHandler(this.cmbVehiculo_Format);
        //
        // lblCliente
        //
        lblCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCliente.AutoSize = true;
        lblCliente.BackColor = Color.Transparent;
        lblCliente.ForeColor = Color.Black;
        lblCliente.Location = new Point(20, 59);
        lblCliente.Name = "lblCliente";
        lblCliente.Size = new Size(44, 15);
        lblCliente.TabIndex = 3;
        lblCliente.Text = "Cliente";
        //
        // cmbCliente
        //
        cmbCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cmbCliente.BackColor = Color.White;
        cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCliente.Location = new Point(150, 55);
        cmbCliente.Name = "cmbCliente";
        cmbCliente.Size = new Size(300, 23);
        cmbCliente.TabIndex = 4;
        //
        // lblDias
        //
        lblDias.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDias.AutoSize = true;
        lblDias.BackColor = Color.Transparent;
        lblDias.ForeColor = Color.Black;
        lblDias.Location = new Point(20, 94);
        lblDias.Name = "lblDias";
        lblDias.Size = new Size(29, 15);
        lblDias.TabIndex = 5;
        lblDias.Text = "Dias";
        //
        // txtDias
        //
        txtDias.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtDias.BackColor = Color.White;
        txtDias.Location = new Point(150, 90);
        txtDias.Name = "txtDias";
        txtDias.Size = new Size(300, 23);
        txtDias.TabIndex = 6;
        //
        // btnCrear
        //
        btnCrear.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCrear.BackColor = Color.LightBlue;
        btnCrear.FlatStyle = FlatStyle.Flat;
        btnCrear.ForeColor = Color.Black;
        btnCrear.Location = new Point(20, 135);
        btnCrear.Name = "btnCrear";
        btnCrear.Size = new Size(160, 32);
        btnCrear.TabIndex = 7;
        btnCrear.Text = "Crear reserva";
        btnCrear.UseVisualStyleBackColor = false;
        this.btnCrear.Click += new EventHandler(this.btnCrear_Click);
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
        btnEditar.TabIndex = 8;
        btnEditar.Text = "Editar dias";
        btnEditar.UseVisualStyleBackColor = false;
        this.btnEditar.Click += new EventHandler(this.btnEditar_Click);
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCancelar.BackColor = Color.LightBlue;
        btnCancelar.FlatStyle = FlatStyle.Flat;
        btnCancelar.ForeColor = Color.Black;
        btnCancelar.Location = new Point(370, 135);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(160, 32);
        btnCancelar.TabIndex = 9;
        btnCancelar.Text = "Cancelar reserva";
        btnCancelar.UseVisualStyleBackColor = false;
        this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
        //
        // btnDevolver
        //
        btnDevolver.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDevolver.BackColor = Color.LightBlue;
        btnDevolver.FlatStyle = FlatStyle.Flat;
        btnDevolver.ForeColor = Color.Black;
        btnDevolver.Location = new Point(545, 135);
        btnDevolver.Name = "btnDevolver";
        btnDevolver.Size = new Size(160, 32);
        btnDevolver.TabIndex = 10;
        btnDevolver.Text = "Registrar devolucion";
        btnDevolver.UseVisualStyleBackColor = false;
        this.btnDevolver.Click += new EventHandler(this.btnDevolver_Click);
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
        btnLimpiar.TabIndex = 11;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
        //
        // lblUltimaAccion
        //
        lblUltimaAccion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUltimaAccion.AutoSize = true;
        lblUltimaAccion.BackColor = Color.Transparent;
        lblUltimaAccion.ForeColor = Color.Black;
        lblUltimaAccion.Location = new Point(20, 182);
        lblUltimaAccion.Name = "lblUltimaAccion";
        lblUltimaAccion.Size = new Size(0, 15);
        lblUltimaAccion.TabIndex = 12;
        lblUltimaAccion.Text = "";
        //
        // FrmReservas
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1200, 750);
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
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmReservas";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renta de Vehiculos - Reservas";
        this.Load += new EventHandler(this.FrmReservas_Load);
        ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvReservas;
    private DataGridViewTextBoxColumn colVehiculo;
    private DataGridViewTextBoxColumn colCliente;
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
