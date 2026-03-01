using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Globalization;

namespace WPF_LoginForm.View
{

    public partial class FacturaView : UserControl
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");

        public FacturaView()
        {
            InitializeComponent();
            VueloActual = new Vuelos1();
            this.DataContext = VueloActual;
        }

        public Vuelos1 VueloActual { get; set; }

        

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
          
            {
                // 1. Crear una conexión a la base de datos
                using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
                {
                    // 2. Crear una consulta SQL para obtener la primera fila de la tabla deseada
                    string query = "SELECT TOP 1 VueloID FROM Reservas ORDER BY ReservaID DESC";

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
                            
                        };

                        // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                        Prueba.Text = vuelo.VueloID.ToString();
                        

                    }

                    reader.Close();
                }
            }
        }

        private void Prueba2_TextChanged(object sender, TextChangedEventArgs e)
        {

            int vueloID = ObtenerVueloID();

            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener el día del vuelo en base al ID del vuelo
                string query = $"SELECT DiaVuelo FROM Vuelos WHERE VueloID = {vueloID}";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba2.Text = vuelo.DiaVuelo.ToString("d");
                }

                reader.Close();
            }

        }


        private void Prueba3_TextChanged(object sender, TextChangedEventArgs e)
        {
            int vueloID = ObtenerVueloID();

            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la hora de despegue basada en el VueloID
                string query = $"SELECT HoraDespegue FROM Vuelos WHERE VueloID = {vueloID}";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba3.Text = vuelo.HoraDespegue.ToString("hh:mm");
                }

                reader.Close();
            }
        }

        private void Prueba4_TextChanged(object sender, TextChangedEventArgs e)
        {
            int vueloID = ObtenerVueloID();

            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener el destino del vuelo en base al ID del vuelo
                string query = $"SELECT Destino FROM Vuelos WHERE VueloID = {vueloID}";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        Destino = reader["Destino"].ToString(),
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba4.Text = vuelo.Destino;

                }

                reader.Close();
            }
        }

        

        public void Prueba6_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la reserva más reciente de la tabla Reservas
                string query = "SELECT TOP 1 * FROM Reservas ORDER BY FechaReserva DESC";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        Pasajeros = (int)reader["CantidadPasajeros"],
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba6.Text = vuelo.Pasajeros.ToString();
                }

                reader.Close();
            }
        }


        private void Prueba7_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la fila más reciente de la tabla Personas
                string query = "SELECT TOP 1 * FROM Personas ORDER BY FechaIngreso DESC";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        Paquete = reader["Paquete"].ToString()
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba7.Text = vuelo.Paquete;
                }

                reader.Close();
            }
        }



        private void Prueba8_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la suma de CantidadMaletas de toda la tabla Personas
                string query = "SELECT SUM(CantidadMaletas) as CantidadMaletas FROM Personas";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    Vuelos1 vuelo = new Vuelos1
                    {
                        CantidadMaletas = reader["CantidadMaletas"] == DBNull.Value ? 0 : (int)reader["CantidadMaletas"]
                    };

                    // 6. Asignar las propiedades del objeto Vuelo a los elementos de la interfaz de usuario
                    Prueba8.Text = vuelo.CantidadMaletas.ToString();
                }

                reader.Close();
            }
        }


        private void Prueba9_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 1. Obtener el ID del vuelo actual
                int vueloID = ObtenerVueloID();

                // 2. Crear una consulta SQL para obtener el precio del vuelo con el ID correspondiente
                string queryPrecio = "SELECT Precio FROM Vuelos WHERE VueloID = @VueloID";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmdPrecio = new SqlCommand(queryPrecio, conn);
                cmdPrecio.Parameters.AddWithValue("@VueloID", vueloID);
                conn.Open();
                decimal precio = (decimal)cmdPrecio.ExecuteScalar();

                // 4. Obtener el paquete de la persona más reciente
                string queryPaquete = "SELECT TOP 1 Paquete FROM Personas ORDER BY FechaIngreso DESC";
                SqlCommand cmdPaquete = new SqlCommand(queryPaquete, conn);
                SqlDataReader reader = cmdPaquete.ExecuteReader();
                Vuelos1 vuelo = new Vuelos1();
                if (reader.Read())
                {
                    vuelo.Paquete = reader["Paquete"].ToString();
                }

                // 5. Calcular el precio total según la cantidad de boletos y el paquete
                int cantidadBoletos = int.Parse(Prueba6.Text);
                decimal precioTotal = precio * cantidadBoletos;

                // 6. Sumar el costo adicional según el tipo de paquete seleccionado
                // 6. Sumar el costo adicional según el tipo de paquete seleccionado
                if (vuelo.Paquete == "Estándar")
                {
                    precioTotal += 120 * cantidadBoletos; // Multiplica el costo adicional por la cantidad de boletos
                }
                else if (vuelo.Paquete == "Premium")
                {
                    precioTotal += 250 * cantidadBoletos; // Multiplica el costo adicional por la cantidad de boletos
                }


                // 7. Asignar el precio total al elemento de la interfaz de usuario
                Prueba9.Text = "$" + precioTotal.ToString();
                reader.Close();
            }
        }



        public int ObtenerVueloID()
        {
            int vueloID = 0;

            // 1. Crear una conexión a la base de datos
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener la primera fila de la tabla deseada
                string query = "SELECT TOP 1 VueloID FROM Reservas ORDER BY ReservaID DESC";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Asignar los valores de las columnas a las propiedades de un objeto Vuelo
                if (reader.Read())
                {
                    vueloID = (int)reader["VueloID"];
                }

                reader.Close();
            }

            return vueloID;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int idVuelo = ObtenerVueloID();

                // 1. Obtener todos los valores de los elementos de la interfaz de usuario
                DateTime fechaVuelo = DateTime.Parse(Prueba2.Text);
                DateTime horaDespegue = DateTime.ParseExact(Prueba3.Text, "HH:mm", CultureInfo.InvariantCulture);
                string destino = Prueba4.Text;
                int cantidadPasajeros = int.Parse(Prueba6.Text);
                string paquete = Prueba7.Text;
                decimal precioBoletos = decimal.Parse(Prueba8.Text);
                decimal precioTotal = decimal.Parse(Prueba9.Text.Substring(1));

                // 2. Crear una conexión a la base de datos
                using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
                {
                    // 3. Crear una consulta SQL para insertar los valores en la tabla Factura
                    string query = @"INSERT INTO Factura (ID_Vuelo, Fecha_Vuelo, HoraDespegue, Destino_Vuelo, Cant_Boletos, Tipo_Paquete, Precio_Boletos, Precio_Total)
                 VALUES (@ID_Vuelo, @Fecha_Vuelo, @HoraDespegue, @Destino_Vuelo, @Cant_Boletos, @Tipo_Paquete, @Precio_Boletos, @Precio_Total)";

                    // 4. Ejecutar la consulta SQL con los valores correspondientes
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID_Vuelo", idVuelo);
                    cmd.Parameters.AddWithValue("@Fecha_Vuelo", fechaVuelo);
                    cmd.Parameters.AddWithValue("@HoraDespegue", horaDespegue);
                    cmd.Parameters.AddWithValue("@Destino_Vuelo", destino);
                    cmd.Parameters.AddWithValue("@Cant_Boletos", cantidadPasajeros);
                    cmd.Parameters.AddWithValue("@Tipo_Paquete", paquete);
                    cmd.Parameters.AddWithValue("@Precio_Boletos", precioBoletos);
                    cmd.Parameters.AddWithValue("@Precio_Total", precioTotal);
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // 5. Cerrar la conexión a la base de datos
                    conn.Close();

                    // 6. Mostrar mensaje de confirmación
                    MessageBox.Show("Compra realizada, gracias por viajar con nosotros");
                }
            }
            catch (FormatException ex)
            {
                // Mostrar un mensaje de error al usuario
                MessageBox.Show("Error en el formato de entrada: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Manejar cualquier otra excepción que se pueda producir durante la inserción de datos
                MessageBox.Show("Ocurrió un error al guardar los datos: " + ex.Message);
            }
        }





        private void PrecioMaletas_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener todas las filas de la tabla Personas
                string query = "SELECT * FROM Personas";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Iterar sobre todas las filas y calcular el costo adicional por las maletas extras
                decimal precioMaletasTotal = 0;
                while (reader.Read())
                {
                    // Verificar si llevan más de una maleta
                    int cantidadMaletas = (int)reader["CantidadMaletas"];
                    if (cantidadMaletas > 1)
                    {
                        precioMaletasTotal += (cantidadMaletas - 1) * 30;
                    }
                }

                // 5. Asignar el precio total de las maletas extras al elemento de la interfaz de usuario
                PrecioMaletas.Text = "$" + precioMaletasTotal.ToString();

                reader.Close();
            }
        }


        private void Prueba10_TextChanged(object sender, TextChangedEventArgs e)
        {
            decimal precioTotal = CalcularPrecioTotal();
            decimal precioMaletasTotal = CalcularPrecioMaletasTotal();
            decimal sumaTotal = precioTotal + precioMaletasTotal;

            Prueba10.Text = "$" + sumaTotal.ToString();
        }

        private decimal CalcularPrecioTotal()
        {
            decimal precioTotal = 0;

            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 1. Obtener el ID del vuelo actual
                int vueloID = ObtenerVueloID();

                // 2. Crear una consulta SQL para obtener el precio del vuelo con el ID correspondiente
                string queryPrecio = "SELECT Precio FROM Vuelos WHERE VueloID = @VueloID";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmdPrecio = new SqlCommand(queryPrecio, conn);
                cmdPrecio.Parameters.AddWithValue("@VueloID", vueloID);
                conn.Open();
                decimal precio = (decimal)cmdPrecio.ExecuteScalar();

                // 4. Obtener el paquete de la persona más reciente
                string queryPaquete = "SELECT TOP 1 Paquete FROM Personas ORDER BY FechaIngreso DESC";
                SqlCommand cmdPaquete = new SqlCommand(queryPaquete, conn);
                SqlDataReader reader = cmdPaquete.ExecuteReader();
                Vuelos1 vuelo = new Vuelos1();
                if (reader.Read())
                {
                    vuelo.Paquete = reader["Paquete"].ToString();
                }

                // 5. Calcular el precio total según la cantidad de boletos y el paquete
                int cantidadBoletos = int.Parse(Prueba6.Text);
                precioTotal = precio * cantidadBoletos;

                // 6. Sumar el costo adicional según el tipo de paquete seleccionado
                if (vuelo.Paquete == "Estándar")
                {
                    precioTotal += 120 * cantidadBoletos; // Multiplica el costo adicional por la cantidad de boletos
                }
                else if (vuelo.Paquete == "Premium")
                {
                    precioTotal += 250 * cantidadBoletos; // Multiplica el costo adicional por la cantidad de boletos
                }

                reader.Close();
            }

            return precioTotal;
        }

        private decimal CalcularPrecioMaletasTotal()
        {
            decimal precioMaletasTotal = 0;

            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // 2. Crear una consulta SQL para obtener todas las filas de la tabla Personas
                string query = "SELECT * FROM Personas";

                // 3. Ejecutar la consulta y leer los resultados
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                // 4. Iterar sobre todas las filas y calcular el costo adicional por las maletas extras
                while (reader.Read())
                {
                    // Verificar si llevan más de una maleta
                    int cantidadMaletas = (int)reader["CantidadMaletas"];
                    if (cantidadMaletas > 1)
                    {
                        precioMaletasTotal += (cantidadMaletas - 1) * 30;
                    }
                }

                reader.Close();
            }

            return precioMaletasTotal;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True"))
            {
                // Abrir la conexión a la base de datos
                conn.Open();

                // Crear y ejecutar la consulta para vaciar la tabla Reservas
                string queryReservas = "TRUNCATE TABLE Reservas";
                SqlCommand cmdReservas = new SqlCommand(queryReservas, conn);
                cmdReservas.ExecuteNonQuery();

                // Crear y ejecutar la consulta para vaciar la tabla Personas
                string queryPersonas = "TRUNCATE TABLE Personas";
                SqlCommand cmdPersonas = new SqlCommand(queryPersonas, conn);
                cmdPersonas.ExecuteNonQuery();

                // Cerrar la conexión a la base de datos
                conn.Close();
            }

        }

    }




    public class Vuelos1 : INotifyPropertyChanged
    {
        private int _vueloID;
        private DateTime _horaDespegue;
        private decimal _precio;
        private DateTime _diaVuelo;
        private string _destino;
        private string _cantidadPasajeros;
        private string _paquete;
        private int _cantidadMaletas;
        private int _Pasajeros;

        public int VueloID
        {
            get { return _vueloID; }
            set { _vueloID = value; OnPropertyChanged(); }
        }

        public DateTime HoraDespegue
        {
            get { return _horaDespegue; }
            set { _horaDespegue = value; OnPropertyChanged(); }
        }

        public decimal Precio
        {
            get { return _precio; }
            set { _precio = value; OnPropertyChanged(); }
        }

        public DateTime DiaVuelo
        {
            get { return _diaVuelo; }
            set { _diaVuelo = value; OnPropertyChanged(); }
        }

        public string Destino
        {
            get { return _destino; }
            set { _destino = value; OnPropertyChanged(); }
        }

        public string CantidadPasajeros
        {
            get { return _cantidadPasajeros; }
            set { _cantidadPasajeros = value; OnPropertyChanged(); }
        }

        public string Paquete
        {
            get { return _paquete; }
            set { _paquete = value; OnPropertyChanged(); }
        }

        public int CantidadMaletas
        {
            get { return _cantidadMaletas; }
            set { _cantidadMaletas = value; OnPropertyChanged(); }
        }
        public int Pasajeros
        {
            get { return _Pasajeros; }
            set { _Pasajeros = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
