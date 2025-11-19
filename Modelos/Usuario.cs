using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Modelos/Usuario.cs
// Modelos/Usuario.cs

namespace SistemaHotel.Modelos
{
    public class Usuario
    {
        public int ID { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }

        // --- NUEVOS CAMPOS ---
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        // ---------------------

        public string Rol { get; set; }
    }
}
