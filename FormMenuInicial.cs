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
    public partial class FormMenuInicial : Form
    {
        public FormMenuInicial()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // 1. Crear una instancia del Formulario de Registro (FormRegistro)
            FormRegistro registro = new FormRegistro();

            // 2. Mostrar el formulario de registro
            registro.Show();

            // 3. Ocultar el menú principal (para no tener dos ventanas abiertas)
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Muestra el cuadro de diálogo de confirmación
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea salir de la aplicación?", // Mensaje
                "Confirmar Salida", // Título de la ventana
                MessageBoxButtons.YesNo, // Botones: Sí y No
                MessageBoxIcon.Question // Icono de pregunta
            );

            // Verifica la respuesta del usuario
            if (resultado == DialogResult.Yes)
            {
                // Si el usuario hace clic en 'Sí', cierra la aplicación.
                Application.Exit();
            }
        }
    }
}
