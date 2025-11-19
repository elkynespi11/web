using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaHotel.Modelos; // Para usar Habitacion y Reserva
using SistemaHotel.Logica;  // Para usar HotelManager

namespace Sistema_Hotelero
{
    public partial class FormReservas : Form
    {
        public FormReservas()
        {
            InitializeComponent();
        }
        private void CargarHabitaciones()
        {

            // 1. OBTENER DATOS DESDE SQL
            List<Habitacion> inventarioCompleto = HotelManager.ObtenerInventarioDesdeDB();

            // 2. FILTRAR solo las disponibles
            List<Habitacion> habitacionesDisponibles = inventarioCompleto
                .Where(h => h.Estado == "Disponible")
                .ToList();

            // 3. ASIGNAR LOS DATOS AL COMBO BOX (cmbHabitaciones)
            // ⬇️ ESTAS LÍNEAS SON CRÍTICAS ⬇️
            cmbHabitaciones.DataSource = null; // Limpia la fuente de datos anterior
            cmbHabitaciones.DataSource = habitacionesDisponibles;

            // Le dice qué propiedad del objeto Habitacion debe mostrar al usuario
            cmbHabitaciones.DisplayMember = "Numero";

            // Le dice qué valor debe tomar internamente (usado para obtener el ID/Número)
            cmbHabitaciones.ValueMember = "Numero";
        }


        private void CalcularCosto()
        {
            // Si no hay habitación seleccionada o las fechas son incorrectas, salimos.
            if (cmbHabitaciones.SelectedItem == null || dtpSalida.Value.Date <= dtpLlegada.Value.Date)
            {
                txtCostoTotal.Text = "0.00";
                return;
            }

            // Obtener los valores necesarios para el cálculo
            Habitacion hab = (Habitacion)cmbHabitaciones.SelectedItem; // Obtener la habitación completa
            DateTime llegada = dtpLlegada.Value.Date;
            DateTime salida = dtpSalida.Value.Date;

            // Calcular la cantidad de noches
            int noches = (salida - llegada).Days;

            if (noches > 0)
            {
                decimal costoTotal = noches * hab.PrecioNoche;

                // CORRECCIÓN CLAVE: Usar "en-US" para forzar el símbolo $
                txtCostoTotal.Text = costoTotal.ToString("C", new System.Globalization.CultureInfo("en-US"));
            }
            else
            {
                txtCostoTotal.Text = "0.00";
            }
        }
        private void CargarHabitacionesDisponibles()
        {
           
            HotelManager.ActualizarInventarioHabitaciones();
            

            // 2. Filtrar la lista actualizada (solo las 'Disponible')
            var habitacionesDisponibles = HotelManager.InventarioHabitaciones
                .Where(h => h.Estado == "Disponible") // Asumo que tienes una lista global en HotelManager
                .ToList();

            // 3. Desenlazar y volver a enlazar (para evitar errores y asegurar la actualización)
            cmbHabitaciones.DataSource = null;

            // 4. Asignar la lista filtrada al ComboBox
            cmbHabitaciones.DataSource = habitacionesDisponibles;

            // 5. Configurar el ComboBox (Asegúrate de que los nombres de las propiedades son correctos)
            cmbHabitaciones.DisplayMember = "NumHabitacion"; // Muestra el número
            cmbHabitaciones.ValueMember = "Numero";

            // Opcional: Seleccionar el primer elemento si la lista no está vacía
            if (cmbHabitaciones.Items.Count > 0)
            {
                cmbHabitaciones.SelectedIndex = 0;
            }
        }

        // Llama a las funciones al cargar el formulario
        private void FormReservas_Load(object sender, EventArgs e)
        {
            
            CargarHabitacionesDisponibles();
            CalcularCosto();
        }

        private void dtpLlegada_ValueChanged(object sender, EventArgs e)
        {
            CalcularCosto();
        }

        private void dtpSalida_ValueChanged(object sender, EventArgs e)
        {
            CalcularCosto();
        }

        private void cmbHabitaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularCosto();
        }
        // FormReservas.cs

        private int ObtenerNumeroHabitacionSeleccionado()
        {
            // IMPLEMENTA AQUÍ LA LÓGICA PARA OBTENER EL NÚMERO DE HABITACIÓN (INT)
            // Esto depende de cómo muestres la lista de habitaciones. 

            // Ejemplo (si usas un ComboBox y la lista de objetos Habitacion):
            // if (cmbHabitaciones.SelectedItem is Habitacion h)
            // {
            //     return h.Numero;
            // }

            return 0; // Devuelve 0 o lanza una excepción si no hay selección válida
        }

        private decimal CalcularCostoTotal()
        {
            // IMPLEMENTA AQUÍ LA LÓGICA PARA CALCULAR EL COSTO TOTAL
            // Multiplicar (PrecioNoche * Días)

            // Ejemplo simple:
            TimeSpan duracion = dtpSalida.Value.Date - dtpLlegada.Value.Date;
            int noches = (int)duracion.TotalDays;

            decimal precioNoche = 0; // DEBES OBTENER ESTO DE LA HABITACIÓN SELECCIONADA

            if (noches > 0)
            {
                return noches * precioNoche;
            }

            return 0;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // --- 1. CAPTURA Y VALIDACIÓN DE DATOS ---

            // 1.1 Validación básica de campos
            if (string.IsNullOrWhiteSpace(txtNombreHuesped.Text) ||
                cmbHabitaciones.SelectedValue == null ||
                dtpLlegada.Value >= dtpSalida.Value)
            {
                MessageBox.Show("Por favor, complete todos los campos y verifique las fechas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1.2 Obtener el número de habitación (CRÍTICO: Validar la conversión)
            int numeroHabitacion;
            if (!int.TryParse(cmbHabitaciones.SelectedValue?.ToString(), out numeroHabitacion) || numeroHabitacion <= 0)
            {
                MessageBox.Show("Error: No se pudo obtener un número de habitación válido de la lista.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1.3 Obtener el resto de los datos
            string nombreHuesped = txtNombreHuesped.Text;
            decimal costoTotal = CalcularCostoTotal(); // Asumo que esta función existe y funciona
            DateTime llegada = dtpLlegada.Value;
            DateTime salida = dtpSalida.Value;


            // --- 2. LLAMADA AL REGISTRO Y MANEJO DE ERRORES (CRÍTICO) ---
            try
            {
                if (HotelManager.RegistrarReserva(
                    numeroHabitacion,
                    nombreHuesped,
                    costoTotal,
                    llegada,
                    salida))
                {
                    // 2.1 Éxito en el Registro de la Reserva

                    // 2.2 Actualizar el estado de la habitación
                    HotelManager.ActualizarEstadoHabitacion(numeroHabitacion, "Reservada");

                    // 2.3 Recargar el ComboBox para que la habitación reservada desaparezca
                    CargarHabitacionesDisponibles();

                    MessageBox.Show("✅ Reserva registrada con éxito y habitación marcada como Reservada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 2.4 Cerrar el formulario de reserva (el Form1 se reactivará y recargará)
                    this.Close();
                }
                else
                {
                    // Fallo en el registro, pero el método de lógica devuelve false
                    MessageBox.Show("❌ Error al registrar la reserva. La lógica de negocio no permitió el registro.", "Error de Lógica", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // 🚨 ATRAPA EL ERROR CRÍTICO Y MUESTRA UN MENSAJE DETALLADO
                // Esto evitará que la aplicación se cierre y te dirá exactamente qué falla (ej. el Foreign Key)
                MessageBox.Show($"❌ Error CRÍTICO de Base de Datos o Lógica: {ex.Message}\n\nDetalle: {ex.InnerException?.Message}", "Error Inesperado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Crea una instancia de Form1 y vuelve a mostrarla
            Form1 principal = new Form1();
            principal.Show();
            this.Close(); // Cierra FormReservas sin guardar nada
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
