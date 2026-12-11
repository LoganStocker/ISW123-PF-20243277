namespace RentaVehiculos.Presentacion;

partial class FrmLogin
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
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblClave = new Label();
        txtClave = new TextBox();
        btnIniciarSesion = new Button();
        SuspendLayout();
        //
        // lblUsuario
        //
        lblUsuario.Anchor = AnchorStyles.None;
        lblUsuario.AutoSize = true;
        lblUsuario.BackColor = Color.Transparent;
        lblUsuario.ForeColor = Color.Black;
        lblUsuario.Location = new Point(180, 110);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(47, 15);
        lblUsuario.TabIndex = 0;
        lblUsuario.Text = "Usuario";
        //
        // txtUsuario
        //
        txtUsuario.Anchor = AnchorStyles.None;
        txtUsuario.BackColor = Color.White;
        txtUsuario.Location = new Point(180, 130);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(240, 23);
        txtUsuario.TabIndex = 1;
        //
        // lblClave
        //
        lblClave.Anchor = AnchorStyles.None;
        lblClave.AutoSize = true;
        lblClave.BackColor = Color.Transparent;
        lblClave.ForeColor = Color.Black;
        lblClave.Location = new Point(180, 170);
        lblClave.Name = "lblClave";
        lblClave.Size = new Size(36, 15);
        lblClave.TabIndex = 2;
        lblClave.Text = "Clave";
        //
        // txtClave
        //
        txtClave.Anchor = AnchorStyles.None;
        txtClave.BackColor = Color.White;
        txtClave.Location = new Point(180, 190);
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(240, 23);
        txtClave.TabIndex = 3;
        txtClave.UseSystemPasswordChar = true;
        //
        // btnIniciarSesion
        //
        btnIniciarSesion.Anchor = AnchorStyles.None;
        btnIniciarSesion.BackColor = Color.LightBlue;
        btnIniciarSesion.FlatStyle = FlatStyle.Flat;
        btnIniciarSesion.ForeColor = Color.Black;
        btnIniciarSesion.Location = new Point(180, 235);
        btnIniciarSesion.Name = "btnIniciarSesion";
        btnIniciarSesion.Size = new Size(240, 35);
        btnIniciarSesion.TabIndex = 4;
        btnIniciarSesion.Text = "Iniciar sesion";
        btnIniciarSesion.UseVisualStyleBackColor = false;
        this.btnIniciarSesion.Click += new EventHandler(this.btnIniciarSesion_Click);
        //
        // FrmLogin
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(600, 400);
        Controls.Add(lblUsuario);
        Controls.Add(txtUsuario);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(btnIniciarSesion);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renta de Vehiculos";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblClave;
    private TextBox txtClave;
    private Button btnIniciarSesion;
}
