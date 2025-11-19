namespace Sistema_Hotelero
{
    partial class FormGestion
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
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            btnVolver = new Button();
            btnFinalizarEstadia = new Button();
            dgvGestionReservas = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGestionReservas).BeginInit();
            SuspendLayout();
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = SystemColors.Control;
            btnCheckIn.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckIn.Location = new Point(85, 397);
            btnCheckIn.Margin = new Padding(3, 4, 3, 4);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(199, 63);
            btnCheckIn.TabIndex = 1;
            btnCheckIn.Text = "Registro  de Entrada";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckOut.Location = new Point(85, 531);
            btnCheckOut.Margin = new Padding(3, 4, 3, 4);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(199, 63);
            btnCheckOut.TabIndex = 2;
            btnCheckOut.Text = "Registro de Salida";
            btnCheckOut.UseVisualStyleBackColor = true;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(85, 753);
            btnVolver.Margin = new Padding(3, 4, 3, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(199, 65);
            btnVolver.TabIndex = 3;
            btnVolver.Text = "Regresar";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnFinalizarEstadia
            // 
            btnFinalizarEstadia.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizarEstadia.Location = new Point(85, 649);
            btnFinalizarEstadia.Margin = new Padding(3, 4, 3, 4);
            btnFinalizarEstadia.Name = "btnFinalizarEstadia";
            btnFinalizarEstadia.Size = new Size(199, 67);
            btnFinalizarEstadia.TabIndex = 4;
            btnFinalizarEstadia.Text = "Liberar Habitacion";
            btnFinalizarEstadia.UseVisualStyleBackColor = true;
            btnFinalizarEstadia.Click += btnFinalizarEstadia_Click;
            // 
            // dgvGestionReservas
            // 
            dgvGestionReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvGestionReservas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvGestionReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGestionReservas.Location = new Point(454, 397);
            dgvGestionReservas.Margin = new Padding(3, 4, 3, 4);
            dgvGestionReservas.Name = "dgvGestionReservas";
            dgvGestionReservas.RowHeadersWidth = 51;
            dgvGestionReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGestionReservas.Size = new Size(728, 285);
            dgvGestionReservas.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(85, -24);
            label1.Name = "label1";
            label1.Size = new Size(1504, 135);
            label1.TabIndex = 6;
            label1.Text = "Registro de las Habitaciones";
            // 
            // FormGestion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._522458188;
            ClientSize = new Size(1503, 880);
            Controls.Add(label1);
            Controls.Add(dgvGestionReservas);
            Controls.Add(btnFinalizarEstadia);
            Controls.Add(btnVolver);
            Controls.Add(btnCheckOut);
            Controls.Add(btnCheckIn);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormGestion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormGestion";
            Load += FormGestion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGestionReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCheckIn;
        private Button btnCheckOut;
        private Button btnVolver;
        private Button btnFinalizarEstadia;
        private DataGridView dgvGestionReservas;
        private Label label1;
    }
}