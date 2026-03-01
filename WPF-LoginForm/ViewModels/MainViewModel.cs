using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPF_LoginForm.View;

namespace WPF_LoginForm.ViewModels
{
    public class MainViewModel: ViewModelBase
    {
        #region Fields



        private ViewModelBase _currentChildView;
        private String _caption;
        private IconChar _icon;
        #endregion

        #region Propiedades
        public ViewModelBase CurrentChildView
        {
            get
            {
                return _currentChildView;
            }
            set
            {
                _currentChildView = value;
                OnPropertyChanged(nameof(CurrentChildView));
            }
        }

        

        public string Caption
        {
            get
            {
                return _caption;
            }
            set
            {
                _caption = value;
                OnPropertyChanged(nameof(Caption));
            }
        }

        public IconChar Icon 
        {
            get
            {
                return _icon;
            }
            set
            {
                _icon = value;
                OnPropertyChanged(nameof(Icon));
            } 
        }
        #endregion

        #region Comandos para interacción del usuario
        public ICommand ShowHomeViewCommand { get;}
        public ICommand ShowAerolineaViewCommand { get; }

        public ICommand ShowPersonasViewCommand { get; }

        public ICommand ShowFacturaViewCommand { get; }
        #endregion

        public MainViewModel()
        {
            #region Se inicializan los comandos
            ShowAerolineaViewCommand = new ViewModelCommand(ExecuteShowAerolineaViewCommand);
            ShowPersonasViewCommand = new ViewModelCommand(ExecuteShowPersonasViewCommand);
            ShowFacturaViewCommand = new ViewModelCommand(ExecuteShowFacturaViewCommand);
            #endregion
            ShowHomeViewCommand = new ViewModelCommand(ExecuteShowHomeViewCommand);
            // Vista predeterminada
            ExecuteShowHomeViewCommand(null);
        }


        private void ExecuteShowHomeViewCommand(object obj)
        {
            CurrentChildView = new HomeViewModel();
            Caption = "Boletería";
            Icon = IconChar.Ticket;
        }

        private void ExecuteShowAerolineaViewCommand (object obj)
        {
            CurrentChildView = new ViewAerolinea();
            Caption = "Vuelos";
            Icon = IconChar.UserGroup;
        }


        private void ExecuteShowPersonasViewCommand(object obj)
        {
            CurrentChildView = new PersonasViewModel();
            Caption = "Personas";
            Icon = IconChar.Person;
        }

        private void ExecuteShowFacturaViewCommand(object obj)
        {
            CurrentChildView = new FacturaViewModel();
            Caption = "Factura";
            Icon = IconChar.MoneyBill;
        }

    }
}
