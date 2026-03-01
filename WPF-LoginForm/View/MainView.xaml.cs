using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Microsoft.VisualBasic;


namespace WPF_LoginForm.View
{
    /// <summary>
    /// Lógica de interacción para MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();

        }
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void pnlControlBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            SendMessage(helper.Handle, 161, 2, 0);
        }
        private void pnlControlBar_MouseEnter(object sender, MouseEventArgs e)
        {
            this.MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
                this.WindowState = WindowState.Maximized;
            else this.WindowState = WindowState.Normal;
        }

        

        private void VolverRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            // Muestra un cuadro de mensaje preguntando si el usuario está seguro de salir
            MessageBoxResult result = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Cierra la ventana actual
                this.Hide();

                // Crea una nueva instancia de la ventana de inicio de sesión
                LoginView loginForm = new LoginView();

                // Muestra la ventana de inicio de sesión
                loginForm.ShowDialog();

                // Cierra esta ventana cuando se cierre la ventana de inicio de sesión
                this.Close();
            }
            else
            {
                // Desmarca el radio button si el usuario elige "No"
                RadioButton radioButton = (RadioButton)sender;
                radioButton.IsChecked = false;
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {

        }

        //private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        //{
        //    if (RadioButton_Checked_1.ch)
        //    {
        //        // Muestra un cuadro de mensaje preguntando si el usuario está seguro de salir
        //        DialogResult result = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //        if (result == DialogResult.Yes)
        //        {
        //            // Cierra la ventana actual
        //            this.Hide();

        //            // Crea una nueva instancia de la ventana de inicio de sesión
        //            LoginForm loginForm = new LoginForm();

        //            // Muestra la ventana de inicio de sesión
        //            loginForm.ShowDialog();

        //            // Cierra esta ventana cuando se cierre la ventana de inicio de sesión
        //            this.Close();
        //        }
        //        else
        //        {
        //            // Desmarca el radio button si el usuario elige "No"
        //            radioButton4.Checked = false;
        //        }
        //    }
        //}
    }
}
