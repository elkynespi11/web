using SistemaHotel.Modelos; // Asumo que estas clases (Usuario, Habitacion, Reserva) están aquí
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Necesario para MessageBox.Show en el manejo de errores

namespace SistemaHotel.Logica
{
    public static class ConexionDB
    {
        // ⬇️ CORRECCIÓN: Se añade TrustServerCertificate=True para evitar el error SSL ⬇️
        public static string CadenaConexion = "Server=DESKTOP-RBN11GI;Database=SistemaHotelDB;Integrated Security=True;TrustServerCertificate=True;";
    }
    

    public static class HotelManager
    {
       
        // Listas en memoria que ahora se llenan desde la DB
        public static List<Usuario> ListaUsuarios = new List<Usuario>();
        public static List<Habitacion> InventarioHabitaciones = new List<Habitacion>();
        public static List<Reserva> ListaReservas = new List<Reserva>();

        private static int _nextUserID = 1;
        private static int _nextReservaID = 1;

        // Constructor estático: se ejecuta la primera vez que se usa la clase
        // LOGICA/HotelManager.cs

        // Constructor estático: se ejecuta la primera vez que se usa la clase
        static HotelManager()
        {
            // Llama al método que se encarga de cargar todo el inventario de la DB
            CargarDatosIniciales();
        }

        // Y asegúrate de que CargarDatosIniciales() incluya la carga del admin:
        public static void CargarDatosIniciales()
        {
            // Cargar el usuario Admin en memoria
            ListaUsuarios.Add(new Usuario { ID = _nextUserID++, NombreUsuario = "admin", Contrasena = "12345", Rol = "Admin" });

            // CARGAR DATOS REALES DE LA BASE DE DATOS
            try
            {
                InventarioHabitaciones = ObtenerInventarioDesdeDB();
                ListaReservas = ObtenerReservasDesdeDB();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos iniciales de la base de datos: " + ex.Message, "Error Crítico");
                InventarioHabitaciones = new List<Habitacion>();
                ListaReservas = new List<Reserva>();
            }
        }


        // ⬇️ MÉTODOS DE SINCRONIZACIÓN DE LISTAS (Nuevos o Modificados) ⬇️

        public static void ActualizarListaReservas()
        {
            ListaReservas = ObtenerReservasDesdeDB();
        }

        public static void ActualizarInventarioHabitaciones()
        {
            InventarioHabitaciones = ObtenerInventarioDesdeDB();
        }


        // ⬇️ MÉTODOS DE OBTENCIÓN DE DATOS (Corregidos) ⬇️

        // LOGICA/HotelManager.cs

        public static List<Habitacion> ObtenerInventarioDesdeDB()
        {
            List<Habitacion> inventario = new List<Habitacion>();

            // Consulta: Solo trae las columnas necesarias
            string query = "SELECT Numero, Tipo, Precio, Estado FROM Habitaciones";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                try
                {
                    conexion.Open();
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Habitacion h = new Habitacion
                        {
                            // ⬇️ SOLUCIÓN: Usamos "Precio" para coincidir con el SELECT (asumiendo que SQL usa Precio) ⬇️
                            Numero = lector.GetInt32(lector.GetOrdinal("Numero")),
                            Tipo = lector.GetString(lector.GetOrdinal("Tipo")),
                            PrecioNoche = lector.GetDecimal(lector.GetOrdinal("Precio")), // Aquí se corrigió el nombre de la columna leída
                            Estado = lector.GetString(lector.GetOrdinal("Estado"))
                        };
                        inventario.Add(h);
                    }
                    lector.Close();
                    return inventario;
                }
                catch (Exception ex)
                {
                    // Muestra un error específico si la lectura de columnas falla.
                    MessageBox.Show("Error al leer habitaciones. Revise la tabla SQL: " + ex.Message, "Error de Lectura de DB");
                    return new List<Habitacion>();
                }
            }
        }

        public static List<Reserva> ObtenerReservasDesdeDB()
        {
            List<Reserva> reservas = new List<Reserva>();
            // Asegúrate que la columna 'NombreHuesped' y el nombre de la tabla 'dbo.Reservas' sean correctos.
            string query = "SELECT ID, NumHabitacion, NombreHuesped, Costo, EstadoReserva, Llegada, Salida FROM dbo.Reservas";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                try
                {
                    conexion.Open();
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        // Asegúrate de que los tipos de datos coincidan (int, string, decimal, DateTime)
                        Reserva r = new Reserva
                        {
                            // CRÍTICO: Leer el ID de la reserva
                            ID = lector.GetInt32(lector.GetOrdinal("ID")),
                            NumHabitacion = lector.GetInt32(lector.GetOrdinal("NumHabitacion")),
                            NombreHuesped = lector.GetString(lector.GetOrdinal("NombreHuesped")),
                            Costo = lector.GetDecimal(lector.GetOrdinal("Costo")),
                            EstadoReserva = lector.GetString(lector.GetOrdinal("EstadoReserva")),
                            Llegada = lector.GetDateTime(lector.GetOrdinal("Llegada")),
                            Salida = lector.GetDateTime(lector.GetOrdinal("Salida"))
                        };
                        reservas.Add(r);
                    }

                    // 🌟 AÑADIDO: Cerrar el lector después de salir del bucle
                    lector.Close();

                    return reservas; // Ahora la lista 'reservas' contendrá datos
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar reservas desde DB: " + ex.Message, "Error Crítico de Carga");
                    return new List<Reserva>(); // Devuelve lista vacía en caso de error
                }
            }
        }

        public static List<Habitacion> ObtenerTodasLasHabitaciones()
        {
            // Devuelve la lista que se llenó desde la DB en el constructor.
            return InventarioHabitaciones;
        }
        // Logica/HotelManager.cs (Añadir dentro de la clase HotelManager)

        public static bool VerificarCredenciales(string usuario, string contrasena)
        {
            // Consulta SQL para buscar un usuario que coincida con el Usuario Y la Contrasena
            // NOTA: Asumo que almacenas la contraseña sin hashear (por la simplicidad del ejemplo)
            string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario AND ContrasenaHash = @Contrasena";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                // Usamos ContrasenaHash porque así llamaste a la columna en el registro.
                comando.Parameters.AddWithValue("@Usuario", usuario);
                comando.Parameters.AddWithValue("@Contrasena", contrasena);

                try
                {
                    conexion.Open();
                    // ExecuteScalar devuelve el primer valor de la primera fila, que será el COUNT(*)
                    int count = (int)comando.ExecuteScalar();

                    // Si count es 1, las credenciales son correctas.
                    return count == 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de conexión al verificar credenciales: " + ex.Message, "Error de DB");
                    return false;
                }
            }
        }
        // ⬇️ LÓGICA DE REGISTRO DE USUARIO (Corregida) ⬇️

        public static bool VerificarDuplicidadUsuario(string usuario, string email)
        {
            string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario OR Email = @Email";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Usuario", usuario);
                comando.Parameters.AddWithValue("@Email", email);

                try
                {
                    conexion.Open();
                    int count = (int)comando.ExecuteScalar();
                    return count > 0; // Si count > 0, es un duplicado
                }
                catch (Exception)
                {
                    return true;
                }
            }
        }

        public static bool RegistrarUsuario(string nombre, string email, string telefono, string usuario, string contrasena)
        {
            // ⬇️ CORRECCIÓN: Chequeo de duplicidad primero ⬇️
            if (VerificarDuplicidadUsuario(usuario, email))
            {
                return false;
            }

            string contrasenaHash = contrasena;
            string query = @"INSERT INTO Usuarios (NombreCompleto, Email, Telefono, Usuario, ContrasenaHash, Rol)
                             VALUES (@NombreCompleto, @Email, @Telefono, @Usuario, @ContrasenaHash, 'Huesped')";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@NombreCompleto", nombre);
                comando.Parameters.AddWithValue("@Email", email);
                comando.Parameters.AddWithValue("@Telefono", telefono);
                comando.Parameters.AddWithValue("@Usuario", usuario);
                comando.Parameters.AddWithValue("@ContrasenaHash", contrasenaHash);

                try
                {
                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // ... (El resto de tus métodos de DB, RegistrarReserva, VerificarCredenciales, RealizarCheckIn, RegistrarCobro, FinalizarEstadia, ValidarLogin, etc., permanecen igual) ...

        // FinalizarEstadia ya está bien, solo depende de que llamemos a la recarga en el formulario.
       

        

        // Este método actualiza el estado en la base de datos (DB)
        // Logica/HotelManager.cs
        // LOGICA/HotelManager.cs

        // Método unificado para actualizar el estado de Reserva y Habitación
        public static bool ActualizarEstadoReservaYHabitacion(int reservaID, string nuevoEstadoReserva, string nuevoEstadoHabitacion)
        {
            // Obtener la habitación para el UPDATE
            int numHabitacion = ListaReservas.FirstOrDefault(r => r.ID == reservaID)?.NumHabitacion ?? 0;

            if (numHabitacion == 0) return false;

            // Consultas
            string queryReserva = "UPDATE Reservas SET EstadoReserva = @EstadoR WHERE ID = @ReservaID";
            string queryHabitacion = "UPDATE Habitaciones SET Estado = @EstadoH WHERE Numero = @NumHabitacion";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    // 1. Actualizar Reserva
                    SqlCommand cmdR = new SqlCommand(queryReserva, conexion, transaccion);
                    cmdR.Parameters.AddWithValue("@EstadoR", nuevoEstadoReserva);
                    cmdR.Parameters.AddWithValue("@ReservaID", reservaID);
                    cmdR.ExecuteNonQuery();

                    // 2. Actualizar Habitación
                    SqlCommand cmdH = new SqlCommand(queryHabitacion, conexion, transaccion);
                    cmdH.Parameters.AddWithValue("@EstadoH", nuevoEstadoHabitacion);
                    cmdH.Parameters.AddWithValue("@NumHabitacion", numHabitacion);
                    cmdH.ExecuteNonQuery();

                    transaccion.Commit();

                    // 3. Actualizar la lista en memoria (InventarioHabitaciones)
                    Habitacion habitacion = InventarioHabitaciones.FirstOrDefault(h => h.Numero == numHabitacion);
                    if (habitacion != null)
                    {
                        habitacion.Estado = nuevoEstadoHabitacion;
                    }
                    // 4. Actualizar la lista en memoria (ListaReservas)
                    Reserva reserva = ListaReservas.FirstOrDefault(r => r.ID == reservaID);
                    if (reserva != null)
                    {
                        reserva.EstadoReserva = nuevoEstadoReserva;
                    }

                    return true;
                }
                catch (Exception)
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

        // Método específico para el paso final (Finalizar Estadia)
        public static bool FinalizarEstadia(int reservaID)
        {
            // El paso final es: Reserva -> 'Finalizada' y Habitación -> 'Disponible'
            return ActualizarEstadoReservaYHabitacion(reservaID, "Finalizada", "Disponible");
        }

        public static bool RegistrarReserva(int numHabitacion, string nombreHuesped, decimal costo, DateTime llegada, DateTime salida)
        {
            // 1. Definir la consulta SQL para insertar la nueva reserva
            string query = @"INSERT INTO dbo.Reservas (NumHabitacion, NombreHuesped, Costo, EstadoReserva, Llegada, Salida)
                     VALUES (@NumHabitacion, @NombreHuesped, @Costo, @EstadoReserva, @Llegada, @Salida)";

            // 2. Definir la consulta SQL para actualizar el estado de la habitación
            // Una habitación reservada debe cambiar de 'Disponible' a 'Reservada'
            string queryUpdateHab = "UPDATE dbo.Habitaciones SET Estado = 'Reservada' WHERE Numero = @NumHabitacion";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    // --- A. Insertar Reserva ---
                    SqlCommand cmdReserva = new SqlCommand(query, conexion, transaccion);
                    cmdReserva.Parameters.AddWithValue("@NumHabitacion", numHabitacion);
                    cmdReserva.Parameters.AddWithValue("@NombreHuesped", nombreHuesped);
                    cmdReserva.Parameters.AddWithValue("@Costo", costo);
                    cmdReserva.Parameters.AddWithValue("@EstadoReserva", "Confirmada"); // Estado inicial
                    cmdReserva.Parameters.AddWithValue("@Llegada", llegada);
                    cmdReserva.Parameters.AddWithValue("@Salida", salida);

                    cmdReserva.ExecuteNonQuery();

                    // --- B. Actualizar Estado de Habitación ---
                    SqlCommand cmdHabitacion = new SqlCommand(queryUpdateHab, conexion, transaccion);
                    cmdHabitacion.Parameters.AddWithValue("@NumHabitacion", numHabitacion);

                    cmdHabitacion.ExecuteNonQuery();

                    // 3. Confirmar la transacción
                    transaccion.Commit();

                    // 4. Sincronizar la lista en memoria (opcional pero recomendado)
                    ActualizarListaReservas();
                    ActualizarInventarioHabitaciones();

                    return true;
                }
                catch (Exception ex)
                {
                    // 5. Revertir la transacción si falla
                    transaccion.Rollback();
                    MessageBox.Show("Error al registrar la reserva en la base de datos: " + ex.Message, "Error de DB");
                    return false;
                }
            }
        }
        // Logica/HotelManager.cs

        public static bool ActualizarEstadoHabitacion(int numeroHabitacion, string nuevoEstado)
        {
            // Consulta SQL para actualizar solo la columna Estado de la tabla Habitaciones,
            // usando el Número de Habitación como identificador.
            string query = "UPDATE Habitaciones SET Estado = @Estado WHERE Numero = @NumeroHabitacion";

            using (SqlConnection conexion = new SqlConnection(ConexionDB.CadenaConexion))
            {
                SqlCommand comando = new SqlCommand(query, conexion);

                // Parámetros para evitar inyección SQL
                comando.Parameters.AddWithValue("@Estado", nuevoEstado);
                comando.Parameters.AddWithValue("@NumeroHabitacion", numeroHabitacion);

                try
                {
                    conexion.Open();
                    int filasAfectadas = comando.ExecuteNonQuery();

                    // Si la base de datos se actualizó correctamente, actualizamos la lista en memoria (InventarioHabitaciones)
                    if (filasAfectadas > 0)
                    {
                        // Buscar la habitación en la lista en memoria
                        Habitacion habitacion = InventarioHabitaciones
                                                    .FirstOrDefault(h => h.Numero == numeroHabitacion);

                        // Actualizar el estado en memoria para que se refleje inmediatamente en otros formularios (FormReserva)
                        if (habitacion != null)
                        {
                            habitacion.Estado = nuevoEstado;
                        }

                        return true; // Éxito
                    }
                    return false; // No se encontró o no se actualizó ninguna fila
                }
                catch (Exception ex)
                {
                    // Opcional: Mostrar un error o registrarlo para debug
                    // MessageBox.Show("Error al actualizar el estado de la habitación: " + ex.Message, "Error DB");
                    return false;
                }
            }
        }
        public static List<Habitacion> ObtenerHabitacionesDisponibles()
        {
            // Filtra la lista en memoria, que fue actualizada por la lógica de gestión (Check-Out)
            return InventarioHabitaciones
                .Where(h => h.Estado == "Disponible")
                .ToList();
        }
    }
}