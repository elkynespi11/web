namespace Sistema_Hotelero
{
    partial class FormRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistro));
            label1 = new Label();
            txtNuevoUsuario = new TextBox();
            txtNuevaContrasena = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtConfirmarContrasena = new TextBox();
            btnCrearCuenta = new Button();
            btnVolverLogin = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtNombreCompleto = new TextBox();
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            btnIniciarSesion = new Button();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 138);
            label1.Name = "label1";
            label1.Size = new Size(79, 22);
            label1.TabIndex = 0;
            label1.Text = "Usuario:";
            // 
            // txtNuevoUsuario
            // 
            txtNuevoUsuario.Location = new Point(201, 140);
            txtNuevoUsuario.Name = "txtNuevoUsuario";
            txtNuevoUsuario.Size = new Size(156, 23);
            txtNuevoUsuario.TabIndex = 1;
            // 
            // txtNuevaContrasena
            // 
            txtNuevaContrasena.Location = new Point(199, 199);
            txtNuevaContrasena.Name = "txtNuevaContrasena";
            txtNuevaContrasena.Size = new Size(158, 23);
            txtNuevaContrasena.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 200);
            label2.Name = "label2";
            label2.Size = new Size(105, 22);
            label2.TabIndex = 3;
            label2.Text = "Contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(-4, 258);
            label3.Name = "label3";
            label3.Size = new Size(201, 22);
            label3.TabIndex = 4;
            label3.Text = "Confirmar Contraseña:";
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.Location = new Point(199, 260);
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.Size = new Size(156, 23);
            txtConfirmarContrasena.TabIndex = 5;
            // 
            // btnCrearCuenta
            // 
            btnCrearCuenta.BackColor = Color.FromArgb(255, 255, 192);
            btnCrearCuenta.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearCuenta.Location = new Point(12, 562);
            btnCrearCuenta.Name = "btnCrearCuenta";
            btnCrearCuenta.Size = new Size(171, 62);
            btnCrearCuenta.TabIndex = 6;
            btnCrearCuenta.Text = "CREAR CUENTA";
            btnCrearCuenta.UseVisualStyleBackColor = false;
            btnCrearCuenta.Click += btnCrearCuenta_Click;
            // 
            // btnVolverLogin
            // 
            btnVolverLogin.BackColor = Color.FromArgb(255, 255, 192);
            btnVolverLogin.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolverLogin.Location = new Point(220, 561);
            btnVolverLogin.Name = "btnVolverLogin";
            btnVolverLogin.Size = new Size(165, 64);
            btnVolverLogin.TabIndex = 7;
            btnVolverLogin.Text = "REGRESAR";
            btnVolverLogin.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 319);
            label4.Name = "label4";
            label4.Size = new Size(81, 22);
            label4.TabIndex = 8;
            label4.Text = "Nombre:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 381);
            label5.Name = "label5";
            label5.Size = new Size(63, 22);
            label5.TabIndex = 9;
            label5.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 448);
            label6.Name = "label6";
            label6.Size = new Size(85, 22);
            label6.TabIndex = 10;
            label6.Text = "Teléfono:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(199, 321);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(156, 23);
            txtNombreCompleto.TabIndex = 11;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(201, 383);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(154, 23);
            txtEmail.TabIndex = 12;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(201, 450);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(154, 23);
            txtTelefono.TabIndex = 13;
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.BackColor = Color.FromArgb(255, 255, 192);
            btnIniciarSesion.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciarSesion.Location = new Point(421, 560);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(168, 63);
            btnIniciarSesion.TabIndex = 14;
            btnIniciarSesion.Text = "Iniciar Sesion";
            btnIniciarSesion.UseVisualStyleBackColor = false;
            btnIniciarSesion.Click += IniciarSesion_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Times New Roman", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(0, 9);
            label7.Name = "label7";
            label7.Size = new Size(589, 109);
            label7.TabIndex = 15;
            label7.Text = "Colony Hotel";
            // 
            // FormRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1313, 662);
            Controls.Add(label7);
            Controls.Add(btnIniciarSesion);
            Controls.Add(txtTelefono);
            Controls.Add(txtEmail);
            Controls.Add(txtNombreCompleto);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnVolverLogin);
            Controls.Add(btnCrearCuenta);
            Controls.Add(txtConfirmarContrasena);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNuevaContrasena);
            Controls.Add(txtNuevoUsuario);
            Controls.Add(label1);
            Name = "FormRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormRegistro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNuevoUsuario;
        private TextBox txtNuevaContrasena;
        private Label label2;
        private Label label3;
        private TextBox txtConfirmarContrasena;
        private Button btnCrearCuenta;
        private Button btnVolverLogin;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtNombreCompleto;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private Button btnIniciarSesion;
        private Label label7;
    }
}