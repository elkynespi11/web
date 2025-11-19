// Necesario para usar la lógica de negocio (HotelManager)
using SistemaHotel.Logica;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Sistema_Hotelero
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
        }

        // En FormRegistro.cs

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            // 1. Obtener datos de los TextBox
            string nombre = txtNombreCompleto.Text.Trim(); // .Trim() para quitar espacios extra
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string usuario = txtNuevoUsuario.Text.Trim();
            string contrasena = txtNuevaContrasena.Text;
            string confirmarContrasena = txtConfirmarContrasena.Text;

            // 2. Validación de campos vacíos
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(confirmarContrasena))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Validación de la confirmación de contraseña
            if (contrasena != confirmarContrasena)
            {
                MessageBox.Show("La contraseña y la confirmación no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Lógica de Registro con manejo de errores (CRÍTICO para evitar el cierre)
            try
            {
                bool registroExitoso = HotelManager.RegistrarUsuario(nombre, email, telefono, usuario, contrasena);

                if (registroExitoso)
                {
                    MessageBox.Show("¡Registro exitoso! Ya puedes iniciar sesión.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Si el registro fue exitoso, redirige al Formulario de Reservas (o Login)
                    // Asumiendo que quieres abrir FormReservas
                    FormReservas formReservas = new FormReservas();
                    formReservas.Show();
                    this.Close(); // Cierra el formulario de registro
                }
                else
                {
                    // Este mensaje se muestra si la función de DB detectó un usuario/email duplicado
                    MessageBox.Show("Error al registrar. El usuario o email ya existe o hubo un fallo en la base de datos.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // 🚨 CAPTURA CUALQUIER EXCEPCIÓN NO ESPERADA (La causa del cierre abrupto)
                MessageBox.Show("Error interno inesperado: " + ex.Message + "\nVerifique la conexión a la DB.", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Función para manejar la navegación de vuelta a Form2
        private void RedirigirAFormReservas()
        {
            // Usamos el FormReservas como destino final después del registro
            FormReservas reservas = new FormReservas();
            reservas.Show();
            this.Close(); // Cierra el FormRegistro
        }

        // Si tienes un botón "Volver", puedes conectarlo a esta función:
        private void btnVolver_Click(object sender, EventArgs e)
        {
            FormMenuInicial menu = new FormMenuInicial();
            menu.Show();
            this.Close();
        }

        // Puedes borrar este método si ya no lo usas
        private void label4_Click(object sender, EventArgs e)
        {
            // No action
        }

        private void IniciarSesion_Click(object sender, EventArgs e)
        {
            // 1. Crear una instancia de Form4
            Form4 login = new Form4();

            // 2. Mostrar la pantalla de Login
            login.Show();

            // 3. Cerrar la pantalla de Registro actual
            this.Close();
        }
    }
}