using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using WPF_LoginForm.AerolineaView;


namespace WPF_LoginForm.View
{

    public partial class VueloDetailsWindow : Window
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");

        private Vuelo _vuelo;
        public Vuelo vueloActual
        {
            get { return _vuelo; }
            set { _vuelo = value; }
        }

        

        public void DoSomethingOnWindow1(object sender)
        {
            Button buttonClicked = sender as Button;

            if (buttonClicked != null)
            {
                switch (buttonClicked.Name)
                {
                    case "Boton_1":
                        MostrarContenido1();
                        break;
                    case "Button_Click_2":
                        MostrarContenido2();
                        break;
                    case "Button_Click_3":
                        MostrarContenido3();
                        break;
                    case "Button_Click_4":
                        MostrarContenido4();
                        break;
                    case "Button_Click_5":
                        MostrarContenido5();
                        break;
                    case "Button_Click_6":
                        MostrarContenido6();
                        break;
                    default:
                        break;
                }
            }
        }

        private AerolineaView _parentWindow;
        public VueloDetailsWindow(AerolineaView parentWindow)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
        }

        


        public void MostrarContenido1()
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la primera fila de la tabla deseada
                string query = "SELECT TOP 1 * FROM Vuelos";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;

                }

                reader.Close();
            }
        }





        public void MostrarContenido2()
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la primera fila de la tabla deseada
                string query = "SELECT * FROM Vuelos ORDER BY (SELECT NULL) OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;
                }

                reader.Close();
            }

        }

        public void MostrarContenido3()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la tercera fila de la tabla deseada
                string query = "SELECT * FROM Vuelos ORDER BY (SELECT NULL) OFFSET 2 ROWS FETCH NEXT 1 ROWS ONLY";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;
                }

                reader.Close();
            }
        }

        public void MostrarContenido4()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la tercera fila de la tabla deseada
                string query = "SELECT * FROM Vuelos ORDER BY (SELECT NULL) OFFSET 3 ROWS FETCH NEXT 1 ROWS ONLY";
                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;
                }

                reader.Close();
            }
        }

        public void MostrarContenido5()
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la quinta fila de la tabla deseada
                string query = "SELECT * FROM Vuelos ORDER BY (SELECT NULL) OFFSET 4 ROWS FETCH NEXT 1 ROWS ONLY";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;
                }

                reader.Close();
            }
        }

        public void MostrarContenido6()
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la sexta fila de la tabla deseada
                string query = "SELECT * FROM Vuelos ORDER BY (SELECT NULL) OFFSET 5 ROWS FETCH NEXT 1 ROWS ONLY";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos vuelo = new Vuelos
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        HoraLlegada = (DateTime)reader["HoraLlegada"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        CantidadPasajeros = (int)reader["CantidadPasajeros"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = (int)reader["NumeroEscalas"],
                        TipoViaje = reader["TipoViaje"].ToString(),
                        TipoAvion = reader["TipoAvion"].ToString(),
                        RegresoID = reader["RegresoID"] as int?,
                        FechaRegreso = reader["FechaRegreso"] as DateTime?
                    };

                    // 5. Asignar el objeto Vuelo a la propiedad vueloActual
                    vueloActual = vuelo;

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    textID_Text.Text = vuelo.VueloID.ToString();
                    texto1_Text.Text = vuelo.Aerolinea;
                    texto2_Text.Text = vuelo.HoraDespegue.ToString("hh:mm tt");
                    texto3_Text.Text = vuelo.Duracion.ToString(@"hh\:mm") + " horas";
                    texto4_Text.Text = "$" + vuelo.Precio.ToString();
                    texto5_Text.Text = vuelo.Destino;
                    texto6_Text.Text = vuelo.NumeroEscalas.ToString();
                    texto7_Text.Text = vuelo.TipoViaje;
                    texto8_Text.Text = vuelo.FechaRegreso.HasValue ? vuelo.FechaRegreso.Value.ToString("d") : "-";
                    texto9_Text.Text = vuelo.HoraLlegada.ToString("hh:mm tt");
                    texto10_Text.Text = vuelo.DiaVuelo.ToString("d");
                    texto11_Text.Text = vuelo.CantidadPasajeros.ToString();
                    texto12_Text.Text = vuelo.TipoAvion;
                }

                reader.Close();
            }
        }





        private int? SolicitarNumeroPasajeros()
        {
            while (true)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox("Por favor, ingrese el número de pasajeros que van a viajar (Disponibles 5 pasajes por persona):", "Número de pasajeros", "1");

                if (string.IsNullOrEmpty(input))
                {
                    return null;
                }

                int.TryParse(input, out int numeroPasajeros);

                if (numeroPasajeros > 0 && numeroPasajeros <= 5)
                {
                    return numeroPasajeros;
                }
                else
                {
                    MessageBox.Show("Ingrese un número válido. Debe ingresar un número entre 1 y 5.");
                }
            }
        }



        private void ActualizarCantidadPasajeros(int vueloID, int numeroPasajeros)
        {
            using (SqlConnection connection = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                connection.Open();
                string query = "UPDATE Vuelos SET CantidadPasajeros = CantidadPasajeros - @numeroPasajeros WHERE VueloID = @vueloID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@numeroPasajeros", numeroPasajeros);
                    command.Parameters.AddWithValue("@vueloID", vueloID);
                    command.ExecuteNonQuery();
                }
            }
        }


        private void InsertarReserva(int vueloID, int numeroPasajeros)
        {
            using (SqlConnection connection = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                connection.Open();
                string query = "INSERT INTO Reservas (VueloID, CantidadPasajeros, FechaReserva) VALUES (@vueloID, @numeroPasajeros, @fechaReserva)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vueloID", vueloID);
                    command.Parameters.AddWithValue("@numeroPasajeros", numeroPasajeros);
                    command.Parameters.AddWithValue("@fechaReserva", DateTime.Now);
                    command.ExecuteNonQuery();
                }
            }
        }


        private int? ObtenerVueloIDPorCodigo(int VueloID)
        {
            int? vueloID = null;

            using (SqlConnection connection = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                connection.Open();
                string query = "SELECT VueloID FROM Vuelos WHERE VueloID = @VueloID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@VueloID", VueloID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            vueloID = reader.GetInt32(0);
                        }
                    }
                }
            }

            return vueloID;
        }



        public void Btn_Reserva_Click(object sender, RoutedEventArgs e)
        {
            bool reservaExitosa = false;

            do
            {
                int? numeroPasajerosNullable = SolicitarNumeroPasajeros();

                if (numeroPasajerosNullable.HasValue)
                {
                    int numeroPasajeros = numeroPasajerosNullable.Value;
                    string codigoVuelo = textID_Text.Text;
                    int vueloID;

                    if (int.TryParse(codigoVuelo, out vueloID))
                    {
                        int? vueloIDNullable = ObtenerVueloIDPorCodigo(vueloID);

                        if (vueloIDNullable.HasValue)
                        {
                            ActualizarCantidadPasajeros(vueloIDNullable.Value, numeroPasajeros);
                            InsertarReserva(vueloIDNullable.Value, numeroPasajeros);
                            MessageBox.Show("Reservación realizada con éxito");
                            reservaExitosa = true;
                        }
                        else
                        {
                            MessageBox.Show("Ocurrió un error con su reservación, vuelva a intentarlo.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error con su reservación, vuelva a intentarlo.");
                    }
                }
                else
                {
                    break; // Salir del bucle si el usuario cancela la operación
                }
            } while (!reservaExitosa);
        }



    }
    public class Vuelos
    {
        public int VueloID { get; set; }
        public string Aerolinea { get; set; }
        public TimeSpan Duracion { get; set; }
        public DateTime HoraDespegue { get; set; }
        public DateTime HoraLlegada { get; set; }
        public decimal Precio { get; set; }
        public DateTime DiaVuelo { get; set; }
        public string Destino { get; set; }
        public int NumeroEscalas { get; set; }
        public int CantidadPasajeros { get; set; }
        public string TipoViaje { get; set; }
        public string TipoAvion { get; set; }
        public int? RegresoID { get; set; }
        public DateTime? FechaRegreso { get; set; }
    }



}
