using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InterfazWPF.ViewModels;

namespace InterfazWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public LoginViewModel LoginVM { get; } = new();
        private BaseViewModel _vistaActual;
        public BaseViewModel VistaActual
        {
            get => _vistaActual;
            set { _vistaActual = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            LoginVM.OnLoginSuccess += () =>
            {
                // Cambia al panel principal
                VistaActual = new MainViewModel();
            };
            VistaActual = LoginVM;
        }
    }

}
