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
using System.Windows.Shapes;
using System.Xml.Linq;

namespace WPF_LoginForm.View
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : Window
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");
        private List<Usuario> usuarios = new List<Usuario>();
        public LoginView()
        {
            InitializeComponent();
            usuarios.Add(new Usuario("Kevin", "1234"));
            usuarios.Add(new Usuario("Joshua", "1234"));

        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            conn.Open();
            string Correo = txtUser.Text;
            string Contra = txtPass.Password;

            // Modificar la consulta SQL para buscar coincidencias en Correo y Contrasena
            SqlCommand checkUserQuery = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE Correo = @Correo AND Contrasena = @Contra", conn);
            checkUserQuery.Parameters.AddWithValue("@Correo", Correo);
            checkUserQuery.Parameters.AddWithValue("@Contra", Contra);

            int userCount = (int)checkUserQuery.ExecuteScalar();

            // Si el usuario se encontró
            if (userCount > 0)
            {
                // Realizar una consulta adicional para obtener el nombre y apellido del usuario
                SqlCommand getNameQuery = new SqlCommand("SELECT Nombre, Apellidos FROM Usuario WHERE Correo = @Correo AND Contrasena = @Contra", conn);
                getNameQuery.Parameters.AddWithValue("@Correo", Correo);
                getNameQuery.Parameters.AddWithValue("@Contra", Contra);

                SqlDataReader reader = getNameQuery.ExecuteReader();
                string Nombre = "";
                string Apellido = "";

                if (reader.Read())
                {
                    Nombre = reader["Nombre"].ToString();
                    Apellido = reader["Apellidos"].ToString();
                }

                reader.Close();

                MessageBox.Show("Bienvenido, " + Nombre + " " + Apellido + "!");

                MainView menu = new MainView();
                menu.Show();

                this.Hide();
            }
            // Si el usuario no se encontró
            else
            {
                MessageBox.Show("Datos incorrectos.");
            }

            conn.Close();
        }



        private void txtUser_TextChanged(object sender, TextChangedEventArgs e)
        {

        }





        private void btnRegistro_Click(object sender, RoutedEventArgs e)
        {
            RegisterView Registro = new RegisterView();
            Registro.Show();
            this.Hide();
        }
    }
}