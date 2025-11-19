using System;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaHotel.Modelos;
using SistemaHotel.Logica;
using Microsoft.Data.SqlClient; // Necesario para hablar con SQL Server



namespace Sistema_Hotelero
{
    public partial class FormGestion : Form
    {
        public FormGestion()
        {
            InitializeComponent();
        }

        private void FormGestion_Load(object sender, EventArgs e)
        {
            // 1. 🔑 CRÍTICO: Recargar los datos del HotelManager desde la DB.
            // ESTA LÍNEA DEBE ASEGURARSE DE LLENAR HotelManager.ListaReservas DESDE SQL.
            HotelManager.CargarDatosIniciales();

            // 2. CRÍTICO: Configurar el DGV antes de cargar datos (para que la selección funcione)
            dgvGestionReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGestionReservas.MultiSelect = false;
            dgvGestionReservas.AllowUserToAddRows = false;

            // 3. Llamar a la función de carga única que usa la lista recién llenada.
            CargarReservasParaGestion();

        }
        private void AjustarAlturaDGV()
        {
            // Nombre del control, si es dgvGestionReservas úsalo aquí
            var dgv = dgvGestionReservas;

            // 1. Deshabilitar la fila de añadir para evitar que interfiera en el cálculo
            dgv.AllowUserToAddRows = false;

            if (dgv.Rows.Count == 0)
            {
                // Si no hay filas, solo muestra el encabezado.
                dgv.Height = dgv.ColumnHeadersHeight + 5;
                return;
            }

            // 2. Calcular la altura
            int alturaTotalFilas = 0;

            // Sumamos la altura de CADA fila (a veces las filas tienen alturas diferentes)
            foreach (DataGridViewRow row in dgv.Rows)
            {
                alturaTotalFilas += row.Height;
            }

            int alturaEncabezado = dgv.ColumnHeadersHeight;

            // Altura final = Altura del Encabezado + Altura de todas las filas + un pequeño margen
            dgv.Height = alturaEncabezado + alturaTotalFilas + 5;
        }
       
        

        private void btnVolver_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            // Check-In: Reserva -> Activa, Habitación -> Ocupada
            if (!ObtenerDatosSeleccionados(out int reservaID, out int numHabitacion)) return;

            if (HotelManager.ActualizarEstadoReservaYHabitacion(reservaID, "Activa", "Ocupada"))
            {
                MessageBox.Show($"Check-In exitoso. Reserva {reservaID} ACTIVADA. Habitación {numHabitacion} OCUPADA.", "Éxito");
                
                CargarReservasParaGestion();
            }
        }
        private void CargarReservasParaGestion()
        {
            HotelManager.ActualizarListaReservas();
            // Si no tienes ActualizarListaReservas(), usa: HotelManager.CargarDatosIniciales();

            // Filtramos solo las reservas que requieren acción...
            List<Reserva> reservasParaGestion = HotelManager.ListaReservas
                .Where(r =>
                     r.EstadoReserva == "Confirmada" ||
                     r.EstadoReserva == "Reservada" ||
                     r.EstadoReserva == "Activa" ||
                     r.EstadoReserva == "Cobrada")
                .ToList();

            dgvGestionReservas.DataSource = null;
            dgvGestionReservas.DataSource = reservasParaGestion;

            // ... (Tu lógica de formato de columnas y AjustarAlturaDGV) ...
            if (dgvGestionReservas.Columns.Contains("Costo"))
            {
                dgvGestionReservas.Columns["Costo"].DefaultCellStyle.Format = "C";
                dgvGestionReservas.Columns["Costo"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("en-US");
            }
            AjustarAlturaDGV();
        }


        private void CargarHabitaciones()
        {
            // Solo actualiza la lista en memoria. No necesita un DGV propio aquí.
            HotelManager.ActualizarInventarioHabitaciones();
        }

        // Dentro de la clase FormGestion.cs (El método del botón que inicia la finalización)

        private void btnFinalizarEstadia_Click(object sender, EventArgs e)
        {
            // Finalizar Estadía (Limpieza Completa): Habitación -> Disponible
            if (!ObtenerDatosSeleccionados(out int reservaID, out int numHabitacion)) return;

            Reserva reserva = HotelManager.ListaReservas.FirstOrDefault(r => r.ID == reservaID);

            if (reserva == null || reserva.EstadoReserva != "Cobrada")
            {
                MessageBox.Show("Solo puede 'Finalizar Estadía' (Limpieza) reservas que ya están COBRADAS.", "Advertencia");
                return;
            }

            if (MessageBox.Show($"¿Confirmar LIMPIEZA y liberar Habitación {numHabitacion}? La reserva se marcará como FINALIZADA.", "Confirmar Limpieza", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // ❌ ANTES: Solo actualizaba la habitación:
                // if (HotelManager.ActualizarEstadoHabitacion(numHabitacion, "Disponible")) 

                // ✅ AHORA: Usamos el método unificado para cambiar el estado de la Reserva y la Habitación.
                // La reserva pasa a 'Finalizada' (estado no incluido en tu filtro).
                if (HotelManager.ActualizarEstadoReservaYHabitacion(reservaID, "Finalizada", "Disponible"))
                {
                    MessageBox.Show($"Limpieza Completa. Habitación {numHabitacion} marcada como DISPONIBLE. Reserva marcada como FINALIZADA.", "Éxito");

                    // Recargar DGV: Ahora que la reserva está en estado "Finalizada", el filtro la excluirá.
                    CargarReservasParaGestion();
                }
                else
                {
                    MessageBox.Show("Error al actualizar la base de datos.", "Error");
                }
            }
        }
        private int obtenerReservaIDSeleccionada()
        {
            // Usa el nombre del DataGridView confirmado: dgvGESTIONRESERVAS
            if (dgvGestionReservas.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dgvGestionReservas.SelectedRows[0];
                // Asumo que la columna de ID se llama "ID"
                if (filaSeleccionada.Cells["ID"].Value != null)
                {
                    return Convert.ToInt32(filaSeleccionada.Cells["ID"].Value);
                }
            }
            return 0;
        }

        // FormGestion.cs

        
        
        // Método de ayuda para obtener datos de la fila seleccionada
        private bool ObtenerDatosSeleccionados(out int reservaID, out int numHabitacion)
        {
            reservaID = 0;
            numHabitacion = 0;

            if (dgvGestionReservas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una reserva de la lista.", "Error de Selección");
                return false;
            }

            // Obtener ID de la Reserva y el Número de Habitación de la fila seleccionada
            // ⚠️ CRÍTICO: Asegúrate de que las columnas se llamen "ID" y "NumHabitacion" en tu DGV
            reservaID = Convert.ToInt32(dgvGestionReservas.CurrentRow.Cells["ID"].Value);
            numHabitacion = Convert.ToInt32(dgvGestionReservas.CurrentRow.Cells["NumHabitacion"].Value);

            return true;
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            // Check-Out: Reserva -> Cobrada, Habitación -> Limpieza
            if (!ObtenerDatosSeleccionados(out int reservaID, out int numHabitacion)) return;

            if (MessageBox.Show("¿Confirmar Check-Out y pasar a Cobrada? La habitación pasará a Limpieza.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (HotelManager.ActualizarEstadoReservaYHabitacion(reservaID, "Cobrada", "Limpieza"))
                {
                    MessageBox.Show($"Check-Out exitoso. Reserva {reservaID} COBRADA. Habitación {numHabitacion} en LIMPIEZA.", "Éxito");
                    CargarReservasParaGestion(); // Refresca el DGV
                }
            }
        }
    }
}
