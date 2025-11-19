using SistemaHotel.Modelos;
using SistemaHotel.Logica;
using System.Globalization;
using System.Collections.Generic; // Para usar List
using System.Linq; // Para usar .Where() y filtrar datos
namespace Sistema_Hotelero
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Form1.cs

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            FormReservas formularioReservas = new FormReservas();

            // ✅ USAR ShowDialog(): El código de Form1 se detiene aquí.
            formularioReservas.ShowDialog();

            // ✅ ESTE CÓDIGO SE EJECUTA INMEDIATAMENTE DESPUÉS DE CERRAR FormReservas.
            // Llama al método que actualiza todo, ¡perfecto!
            RecargarDatosPrincipal();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
        "¿Está seguro de que desea salir del sistema?",
        "Confirmar Salida",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RecargarDatosPrincipal();
           
        }
        // Form1.cs

        public void ActualizarDGVs()
        {
            // Asegurarse de que las listas de HotelManager estén sincronizadas con la DB.
            // Llama al método que usamos antes para cargar datos de la DB
            HotelManager.CargarDatosIniciales();

            // 1. DGV de RESERVAS (El que da error)
            // El orden es crucial: Desenlazar, re-enlazar a la lista actualizada, y refrescar.
            dgvReservasActivas.DataSource = null;
            dgvReservasActivas.DataSource = HotelManager.ListaReservas;

            // Opcional: Autoajustar las columnas para que los datos se vean bien
            dgvReservasActivas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // 2. DGV de HABITACIONES (Si también lo tienes)
            // Si tu inventario de habitaciones también está en un DGV, repite el proceso:
            // dgvHabitaciones.DataSource = null; 
            // dgvHabitaciones.DataSource = HotelManager.InventarioHabitaciones;
            // dgvHabitaciones.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void AjustarAlturaDGV()
        {
            // Usando el nombre correcto: dgvReservasActivas
            if (dgvReservasActivas.Rows.Count == 0)
            {
                // Altura mínima si no hay datos
                dgvReservasActivas.Height = dgvReservasActivas.ColumnHeadersHeight + 5;
                return;
            }

            int alturaFila = dgvReservasActivas.Rows[0].Height;
            int alturaEncabezado = dgvReservasActivas.ColumnHeadersHeight;
            int numeroFilas = dgvReservasActivas.Rows.Count;

            // Fórmula: Altura del Encabezado + (Número de Filas * Altura de una Fila) + Margen
            dgvReservasActivas.Height = alturaEncabezado + (numeroFilas * alturaFila) + 5;
        }
        private void CargarReservasActivas()
        {// 1. Asegúrate de que dgvReservasActivas está configurado para la lista
            dgvReservasActivas.AllowUserToAddRows = false;
            dgvReservasActivas.RowHeadersVisible = false;

            // 2. Filtrar solo las reservas que están activas o pendientes de check-in (para mostrar en el tablero principal)
            List<Reserva> reservasActivas = HotelManager.ListaReservas
                .Where(r => r.EstadoReserva == "Reservada" || r.EstadoReserva == "Confirmada" || r.EstadoReserva == "Activa")
                .ToList();

            // 3. Asignar datos
            dgvReservasActivas.DataSource = null;
            dgvReservasActivas.DataSource = reservasActivas;

            // ... (Resto de tu lógica de formato de DGV y AjustarAlturaDGV) ...

            if (dgvReservasActivas.Columns.Contains("Costo"))
            {
                dgvReservasActivas.Columns["Costo"].DefaultCellStyle.Format = "C";
                dgvReservasActivas.Columns["Costo"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("en-US");

                if (dgvReservasActivas.Columns.Contains("NombreHuesped"))
                {
                    dgvReservasActivas.Columns["NombreHuesped"].HeaderText = "Huésped Registrado";
                }
            }
        }

        private void btnCheckInOut_Click(object sender, EventArgs e)
        {
            // 1. Crea y muestra el formulario de gestión en modo modal.
            FormGestion formularioGestion = new FormGestion();
            formularioGestion.ShowDialog(); // Form1 se pausa aquí.

            // 2. 🔑 CRÍTICO: ¡Eliminar this.Hide()! 
            //    Cuando formularioGestion.Close() se llama, la ejecución continúa aquí.

            // 3. Recarga los datos en Form1 para mostrar los cambios de estado (Check-In/Check-Out).
            RecargarDatosPrincipal();

            // El Form1 se reactivará automáticamente.
        }

        // Form1.cs

        private void CargarDGVInventario()
        {
            // El Form1.Load o cualquier botón de recarga debe hacer esto:
            HotelManager.ActualizarInventarioHabitaciones(); // Recarga la lista en memoria desde la DB
                                                             // dgvInventario.DataSource = HotelManager.InventarioHabitaciones; // Enlaza la lista actualizada
        }
        // Form1.cs

        // Form1.cs

        public void RecargarDatosPrincipal()
        {
            // Carga los datos frescos desde la DB a las listas estáticas de HotelManager
            // (Asegúrate de que este método recargue las listas ListaReservas e InventarioHabitaciones)
            HotelManager.CargarDatosIniciales();

            // 1. Recarga el DGV de reservas activas (la tabla principal)
            CargarReservasActivas();

            // 2. Si hay un DGV o un panel de estado de habitaciones, recárgalo aquí:
            // CargarHabitacionesDisponibles(); 

            this.Refresh();
        }
    }
}
