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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SqlClient;
using System.Configuration;



namespace WPF_LoginForm.View
{
    public partial class PersonasView : UserControl
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");


        private string name;
        private string lastName;
        private int maletas;
        private string cedula;
        public PersonasView()
        {
            InitializeComponent();
        }

        private bool ContainsOnlyLetters(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return true;
        }

        private void Txt_Name_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (ContainsOnlyLetters(textBox.Text))
            {
                name = textBox.Text;
            }
            else
            {
                MessageBox.Show("Por favor, ingrese solo letras.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                textBox.Text = ""; // Limpia el contenido del cuadro de texto
            }
        }

        private void Txt_LastName_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (ContainsOnlyLetters(textBox.Text))
            {
                lastName = textBox.Text;
            }
            else
            {
                MessageBox.Show("Por favor, ingrese solo letras.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                textBox.Text = ""; // Limpia el contenido del cuadro de texto
            }
        }


        private void Txt_Maletas_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            int parsedValue;

            if (int.TryParse(textBox.Text, out parsedValue) && parsedValue > 0)
            {
                maletas = parsedValue;
            }
            else
            {
                MessageBox.Show("Por favor, ingrese solo números positivos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                textBox.Text = ""; // Limpia el contenido del cuadro de texto
            }
        }


        private void Txt_Cedula_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            long parsedValue;

            if (long.TryParse(textBox.Text, out parsedValue) && parsedValue > 0)
            {
                cedula = parsedValue.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, ingrese solo números positivos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                textBox.Text = ""; // Limpia el contenido del cuadro de texto
            }
        }


        private bool IsValidCedula(string cedula)
        {
            if (cedula.Length != 9)
            {
                return false;
            }

            foreach (char c in cedula)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ContainsWhitespace(params string[] inputs)
        {
            foreach (string input in inputs)
            {
                if (string.IsNullOrWhiteSpace(input) || input.Contains(" "))
                {
                    return true;
                }
            }
            return false;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValidCedula(cedula) || ContainsWhitespace(name, lastName))
            {
                MessageBox.Show("La cédula debe contener exactamente 9 dígitos y solo números. Los campos de nombre y apellido no deben contener espacios en blanco.");
                return;
            }

            // Verificar si se agregó más de una maleta
            if (maletas > 1)
            {
                MessageBoxResult result = MessageBox.Show("Por más de una maleta se cobrará un monto extra de $30 USD. ¿Desea continuar?", "Advertencia", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }

            if (cbPaquete.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor seleccione un paquete.");
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["YourConnectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                int cantidadPasajeros = 0;
                int pasajerosRegistrados = 0;

                // Obtener la cantidad de pasajeros de la tabla Reservas
                using (SqlCommand command = new SqlCommand("SELECT TOP 1 CantidadPasajeros FROM Reservas ORDER BY ReservaID DESC", connection))
                {
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        cantidadPasajeros = reader.GetInt32(0);
                    }
                    reader.Close();
                }

                // Contar cuántos registros ya existen en la tabla Personas
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Personas", connection))
                {
                    pasajerosRegistrados = (int)command.ExecuteScalar();
                }

                // Verificar si se alcanzó el límite de pasajeros
                if (pasajerosRegistrados >= cantidadPasajeros)
                {
                    MessageBox.Show("No se pueden agregar más pasajeros.");
                    return;
                }


                // Generar un código aleatorio de 6 dígitos
                Random random = new Random();
                int codigoPasajero = random.Next(100000, 999999);

                // Insertar la información en la tabla Personas
                using (SqlCommand command = new SqlCommand("INSERT INTO Personas (Cedula, Nombre, Apellido, CantidadMaletas, Pasajeros, CodigoPasajero, Paquete) VALUES (@Cedula, @Nombre, @Apellido, @CantidadMaletas, @Pasajeros, @CodigoPasajero, @Paquete)", connection))
                {
                    command.Parameters.AddWithValue("@Cedula", cedula);
                    command.Parameters.AddWithValue("@Nombre", name);
                    command.Parameters.AddWithValue("@Apellido", lastName);
                    command.Parameters.AddWithValue("@CantidadMaletas", maletas);
                    command.Parameters.AddWithValue("@Pasajeros", cantidadPasajeros);
                    command.Parameters.AddWithValue("@CodigoPasajero", codigoPasajero.ToString());

                    // Agregar el paquete seleccionado
                    ComboBoxItem selectedPaquete = (ComboBoxItem)cbPaquete.SelectedItem;
                    command.Parameters.AddWithValue("@Paquete", selectedPaquete.Content.ToString());

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Información guardada correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("Error al guardar la información.");
                    }
                }
            }
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Paquetes PaquetesView = new Paquetes();

            PaquetesView.Show();

            
        }

        private void cbPaquete_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
