namespace Sistema_Hotelero
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnNuevaReserva = new Button();
            btnCheckInOut = new Button();
            dgvReservasActivas = new DataGridView();
            btnSalir = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReservasActivas).BeginInit();
            SuspendLayout();
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.BackColor = Color.FromArgb(255, 255, 192);
            btnNuevaReserva.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaReserva.Location = new Point(43, 309);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(174, 52);
            btnNuevaReserva.TabIndex = 1;
            btnNuevaReserva.Text = "Nueva Reserva";
            btnNuevaReserva.UseVisualStyleBackColor = false;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.BackColor = Color.FromArgb(255, 255, 192);
            btnCheckInOut.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckInOut.Location = new Point(43, 410);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Size = new Size(174, 55);
            btnCheckInOut.TabIndex = 2;
            btnCheckInOut.Text = "Registro de Entrada y Salida";
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // dgvReservasActivas
            // 
            dgvReservasActivas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvReservasActivas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvReservasActivas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservasActivas.Location = new Point(361, 309);
            dgvReservasActivas.Name = "dgvReservasActivas";
            dgvReservasActivas.Size = new Size(625, 119);
            dgvReservasActivas.TabIndex = 4;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 255, 192);
            btnSalir.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(43, 511);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(174, 53);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(90, 103);
            label1.Name = "label1";
            label1.Size = new Size(1143, 109);
            label1.TabIndex = 7;
            label1.Text = "Estado de las Habitaciones";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1312, 662);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(dgvReservasActivas);
            Controls.Add(btnCheckInOut);
            Controls.Add(btnNuevaReserva);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservasActivas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnNuevaReserva;
        private Button btnCheckInOut;
        private DataGridView dgvReservasActivas;
        private Button btnSalir;
        private Label label1;
    }
}
