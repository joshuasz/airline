using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WPF_LoginForm.ViewModels.ViewAerolinea;

namespace WPF_LoginForm.AerolineaView
{
    public class Facturacion
    {
        public List<Vuelo> VuelosFacturados { get; set; }

        public Facturacion()
        {
            VuelosFacturados = new List<Vuelo>();
        }

        public void AgregarVueloFacturado(Vuelo vuelo)
        {
            VuelosFacturados.Add(vuelo);
        }
    }
}
