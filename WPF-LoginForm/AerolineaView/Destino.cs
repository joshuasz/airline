using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_LoginForm.AerolineaView
{
    public class Destino
    {   //Creamos la ciudad de destino y una lisca qe contenga la aerolinea
        public string Ciudad { get; set; }
        public List<Aerolinea> Aerolineas { get; set; }
    }
}
