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
        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(40, 30);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(47, 15);
        lblUsuario.TabIndex = 0;
        lblUsuario.Text = "Usuario";
        //
        // txtUsuario
        //
        txtUsuario.Location = new Point(40, 50);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(240, 23);
        txtUsuario.TabIndex = 1;
        //
        // lblClave
        //
        lblClave.AutoSize = true;
        lblClave.Location = new Point(40, 85);
        lblClave.Name = "lblClave";
        lblClave.Size = new Size(36, 15);
        lblClave.TabIndex = 2;
        lblClave.Text = "Clave";
        //
        // txtClave
        //
        txtClave.Location = new Point(40, 105);
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(240, 23);
        txtClave.TabIndex = 3;
        txtClave.UseSystemPasswordChar = true;
        //
        // btnIniciarSesion
        //
        btnIniciarSesion.Location = new Point(40, 145);
        btnIniciarSesion.Name = "btnIniciarSesion";
        btnIniciarSesion.Size = new Size(240, 30);
        btnIniciarSesion.TabIndex = 4;
        btnIniciarSesion.Text = "Iniciar sesion";
        btnIniciarSesion.UseVisualStyleBackColor = true;
        this.btnIniciarSesion.Click += new EventHandler(this.btnIniciarSesion_Click);
        //
        // FrmLogin
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 200);
        Controls.Add(lblUsuario);
        Controls.Add(txtUsuario);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(btnIniciarSesion);
        Name = "FrmLogin";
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
