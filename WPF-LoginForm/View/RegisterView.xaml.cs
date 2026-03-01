using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.SqlClient;
using System.Text.RegularExpressions;




namespace WPF_LoginForm.View
{
    /// <summary>
    /// Lógica de interacción para RegisterView.xaml
    /// </summary>
    public partial class RegisterView : Window
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");
        public RegisterView()
        {
            InitializeComponent();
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

        private void txtUser_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            LoginView Login = new LoginView();
            Login.Show();
            this.Hide();
        }

        private void txtNameN(object sender, TextChangedEventArgs e)
        {

        }

        private void txtLastNameN(object sender, TextChangedEventArgs e)
        {

        }

        private void btnCrear_Click(object sender, RoutedEventArgs e)
        {
            conn.Open();
            string Nombre = txtName.Text;
            string Apellido = txtLastName.Text;
            string Correo = txtCorreoN.Text;
            string Contra = txtPassN.Password;

            if (ContainsNumbers(Nombre) || ContainsNumbers(Apellido))
            {
                MessageBox.Show("El nombre y apellido no deben contener números.");
                conn.Close();
                return;
            }

            SqlCommand checkUserQuery = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE Correo = @Correo", conn);
            checkUserQuery.Parameters.AddWithValue("@Correo", Correo);
            int userCount = (int)checkUserQuery.ExecuteScalar();
            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Apellido) || string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Contra))
            {
                MessageBox.Show("No se puede registrar usuarios con información vacía.");
            }
            else if (userCount > 0)
            {
                MessageBox.Show("El correo ya se encuentra registrado");
            }
            else
            {
                SqlCommand query = new SqlCommand("INSERT INTO Usuario (Nombre, Apellidos, Correo, Contrasena) VALUES(@Nombre, @Apellido, @Correo, @Contrasena)", conn);
                query.Parameters.AddWithValue("@Nombre", Nombre);
                query.Parameters.AddWithValue("@Apellido", Apellido);
                query.Parameters.AddWithValue("@Correo", Correo);
                query.Parameters.AddWithValue("@Contrasena", Contra);
                int r = query.ExecuteNonQuery();

                if (r > 0)
                {
                    MessageBox.Show("Usuario creado con exito");
                }
                else
                {
                    MessageBox.Show("Ha ocurrido un error");
                }
            }
            conn.Close();
        }

        private bool ContainsNumbers(string text)
        {
            return Regex.IsMatch(text, @"\d");
        }
    }

    
    }


