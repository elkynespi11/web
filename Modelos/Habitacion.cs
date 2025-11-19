using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaHotel.Modelos
{
    public class Habitacion
    {
        public int Numero { get; set; }
        public string Tipo { get; set; } // Ejemplo: "Doble", "Suite"
        public decimal PrecioNoche { get; set; }
        public string Estado { get; set; } // Ejemplo: "Disponible", "Ocupada"

        public override string ToString()
        {
            // La CultureInfo("en-US") fuerza el uso del símbolo de dólar ($)
            return $"Hab. {Numero} - {Tipo} ({PrecioNoche.ToString("C", new CultureInfo("en-US"))}/noche)";
        }
    }
}
