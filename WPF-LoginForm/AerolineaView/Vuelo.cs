using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_LoginForm.AerolineaView
{
    public class Vuelo
    {
        public Destino Destino { get; set; }
        public Aerolinea Aerolinea { get; set; }
        public int EspaciosDisponibles { get; set; }
        public DateTime HoraDespegue { get; set; }
        public DateTime HoraLlegada { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaSalida { get; internal set; }
    }
}
