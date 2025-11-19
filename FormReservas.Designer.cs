namespace Sistema_Hotelero
{
    partial class FormReservas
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
            lblTelefono = new Label();
            txtNombreHuesped = new TextBox();
            txtTelefono = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dtpLlegada = new DateTimePicker();
            lblSalida = new Label();
            dtpSalida = new DateTimePicker();
            lblHabitacion = new Label();
            cmbHabitaciones = new ComboBox();
            lblCostoTotal = new Label();
            txtCostoTotal = new TextBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(732, 112);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(59, 17);
            lblTelefono.TabIndex = 1;
            lblTelefono.Text = "Telefono";
            // 
            // txtNombreHuesped
            // 
            txtNombreHuesped.Location = new Point(845, 80);
            txtNombreHuesped.Name = "txtNombreHuesped";
            txtNombreHuesped.Size = new Size(212, 23);
            txtNombreHuesped.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(845, 109);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(212, 23);
            txtTelefono.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(799, 12);
            label1.Name = "label1";
            label1.Size = new Size(309, 31);
            label1.TabIndex = 4;
            label1.Text = "Informacion del Huesped";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(732, 83);
            label2.Name = "label2";
            label2.Size = new Size(56, 17);
            label2.TabIndex = 5;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(766, 154);
            label3.Name = "label3";
            label3.Size = new Size(407, 24);
            label3.TabIndex = 6;
            label3.Text = "Detalles de la Reserva (Fechas y Habitación)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(732, 199);
            label4.Name = "label4";
            label4.Size = new Size(51, 17);
            label4.TabIndex = 7;
            label4.Text = "Fecha: ";
            // 
            // dtpLlegada
            // 
            dtpLlegada.Location = new Point(833, 199);
            dtpLlegada.Name = "dtpLlegada";
            dtpLlegada.Size = new Size(249, 23);
            dtpLlegada.TabIndex = 8;
            dtpLlegada.ValueChanged += dtpLlegada_ValueChanged;
            // 
            // lblSalida
            // 
            lblSalida.AutoSize = true;
            lblSalida.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSalida.Location = new Point(732, 259);
            lblSalida.Name = "lblSalida";
            lblSalida.Size = new Size(46, 17);
            lblSalida.TabIndex = 9;
            lblSalida.Text = "Salida:";
            // 
            // dtpSalida
            // 
            dtpSalida.Location = new Point(833, 256);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(249, 23);
            dtpSalida.TabIndex = 10;
            dtpSalida.ValueChanged += dtpSalida_ValueChanged;
            // 
            // lblHabitacion
            // 
            lblHabitacion.AutoSize = true;
            lblHabitacion.BackColor = Color.Transparent;
            lblHabitacion.Font = new Font("Times New Roman", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHabitacion.Location = new Point(853, 300);
            lblHabitacion.Name = "lblHabitacion";
            lblHabitacion.Size = new Size(188, 19);
            lblHabitacion.TabIndex = 11;
            lblHabitacion.Text = "Seleccionar Habitación:";
            // 
            // cmbHabitaciones
            // 
            cmbHabitaciones.FormattingEnabled = true;
            cmbHabitaciones.Location = new Point(845, 340);
            cmbHabitaciones.Name = "cmbHabitaciones";
            cmbHabitaciones.Size = new Size(212, 23);
            cmbHabitaciones.TabIndex = 12;
            cmbHabitaciones.SelectedIndexChanged += cmbHabitaciones_SelectedIndexChanged;
            // 
            // lblCostoTotal
            // 
            lblCostoTotal.AutoSize = true;
            lblCostoTotal.BackColor = Color.Transparent;
            lblCostoTotal.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCostoTotal.Location = new Point(899, 394);
            lblCostoTotal.Name = "lblCostoTotal";
            lblCostoTotal.Size = new Size(110, 22);
            lblCostoTotal.TabIndex = 13;
            lblCostoTotal.Text = "Costo Total:";
            // 
            // txtCostoTotal
            // 
            txtCostoTotal.Location = new Point(845, 437);
            txtCostoTotal.Name = "txtCostoTotal";
            txtCostoTotal.Size = new Size(212, 23);
            txtCostoTotal.TabIndex = 14;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(53, 558);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(184, 56);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Guardar la Reserva";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(268, 558);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(171, 56);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(1259, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(42, 38);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "X";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.caption;
            ClientSize = new Size(1313, 662);
            Controls.Add(btnSalir);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCostoTotal);
            Controls.Add(lblCostoTotal);
            Controls.Add(cmbHabitaciones);
            Controls.Add(lblHabitacion);
            Controls.Add(dtpSalida);
            Controls.Add(lblSalida);
            Controls.Add(dtpLlegada);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelefono);
            Controls.Add(txtNombreHuesped);
            Controls.Add(lblTelefono);
            Name = "FormReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormReservas";
            Load += FormReservas_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTelefono;
        private TextBox txtNombreHuesped;
        private TextBox txtTelefono;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dtpLlegada;
        private Label lblSalida;
        private DateTimePicker dtpSalida;
        private Label lblHabitacion;
        private ComboBox cmbHabitaciones;
        private Label lblCostoTotal;
        private TextBox txtCostoTotal;
        private Button btnRegistrar;
        private Button btnCancelar;
        private Button btnSalir;
    }
}