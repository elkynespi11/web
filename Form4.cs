using SistemaHotel.Logica;
using SistemaHotel.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_Hotelero
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Advertencia");
                return;
            }

            // 1. Llamar a la lógica de verificación
            if (HotelManager.VerificarCredenciales(usuario, contrasena))
            {
                MessageBox.Show("¡Inicio de sesión exitoso!", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Abrir la pantalla principal (Form1)
                Form1 principal = new Form1();
                principal.Show();
                this.Hide(); // O this.Close() si quieres cerrar el formulario de login.
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            FormMenuInicial menu = new FormMenuInicial();
            menu.Show();
            this.Close();
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            // 1. Crear una instancia del FormMenuInicial
            FormMenuInicial menu = new FormMenuInicial();

            // 2. Mostrar la pantalla del Menú Inicial
            menu.Show();

            // 3. Cerrar el formulario de Login actual
            this.Close();
        }
    }

}
