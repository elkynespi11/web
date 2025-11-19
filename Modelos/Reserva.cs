using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaHotel.Modelos
{
    public class Reserva
    {
        public int ID { get; set; }
        public int NumHabitacion { get; set; }
        public string NombreHuesped { get; set; }
        public DateTime Llegada { get; set; }
        public DateTime Salida { get; set; }
        public decimal Costo { get; set; }
        public string EstadoReserva { get; set; } // Ejemplo: "Activa", "Cancelada", "Finalizada"
    }
}
