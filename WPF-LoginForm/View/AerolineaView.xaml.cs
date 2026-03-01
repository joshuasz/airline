using System;
using System.Collections.Generic;
using System.Globalization;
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
using WPF_LoginForm.AerolineaView;
using System.Data.SqlClient;

namespace WPF_LoginForm.View
{
    
    public partial class AerolineaView : UserControl
    {
        SqlConnection conn = new SqlConnection("Data Source=DANIEL;Initial Catalog=BD_JH;Integrated Security=True");

        public AerolineaView()
        {
            InitializeComponent();
            dataGridVuelos.IsReadOnly = true;
            InicializarDatos();
        }




        private void InicializarDatos()
        {
            conn.Open();

            using (SqlCommand command = new SqlCommand("SELECT * FROM VuelosConEscalasFormato", conn))
            {
                SqlDataReader reader = command.ExecuteReader();

                List<Vuelo> vuelos = new List<Vuelo>();

                while (reader.Read())
                {
                    vuelos.Add(new Vuelo
                    {
                        VueloID = (int)reader["VueloID"],
                        Aerolinea = reader["Aerolinea"].ToString(),
                        Duracion = (TimeSpan)reader["Duracion"],
                        HoraDespegue = (DateTime)reader["HoraDespegue"],
                        Precio = (decimal)reader["Precio"],
                        DiaVuelo = (DateTime)reader["DiaVuelo"],
                        Destino = reader["Destino"].ToString(),
                        NumeroEscalas = reader["NumeroEscalas"].ToString()
                    });

                    dataGridVuelos.ItemsSource = vuelos;
                }

                conn.Close();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido1();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido2();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido3();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido4();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();

        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido5();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();

        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            VueloDetailsWindow vueloDetailsWindow = new VueloDetailsWindow(this);
            vueloDetailsWindow.MostrarContenido6();
            vueloDetailsWindow.Owner = Window.GetWindow(this);
            vueloDetailsWindow.ShowDialog();

        }
    }

    public class Vuelo
    {
        public int VueloID { get; set; }
        public string Aerolinea { get; set; }
        public TimeSpan Duracion { get; set; }
        public DateTime HoraDespegue { get; set; }
        public decimal Precio { get; set; }
        public DateTime DiaVuelo { get; set; }
        public string Destino { get; set; }
        public string NumeroEscalas { get; set; }

        public static implicit operator Vuelo(Vuelos v)
        {
            return new Vuelo
            {
                VueloID = v.VueloID,
                Aerolinea = v.Aerolinea,
                Duracion = v.Duracion,
                HoraDespegue = v.HoraDespegue,
                Precio = v.Precio,
                DiaVuelo = v.HoraDespegue.Date,
                Destino = v.Destino,
                NumeroEscalas = v.NumeroEscalas.ToString(),
            };
        }
    }



}
