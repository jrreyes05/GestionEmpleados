using GestionEmpleados.Models;
using GestionEmpleados.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GestionEmpleados.Pages
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Empleado> _empleados;

        public MainPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
            _empleados = new ObservableCollection<Empleado>();

            // Configurar binding context para el RefreshView
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarEmpleadosAsync();
        }

        private async Task CargarEmpleadosAsync()
        {
            try
            {
                var empleados = await _databaseService.GetEmpleadosAsync();

                _empleados.Clear();
                foreach (var empleado in empleados)
                {
                    _empleados.Add(empleado);
                }

                empleadosCollectionView.ItemsSource = _empleados;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar los empleados: {ex.Message}", "OK");
            }
        }

        private async void OnAgregarEmpleadoClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AgregarEmpleadoPage(_databaseService));
        }

        // Propiedad para el RefreshView
        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set
            {
                _isRefreshing = value;
                OnPropertyChanged();
            }
        }

        // Comando para refrescar
        public ICommand RefreshCommand => new Command(async () =>
        {
            IsRefreshing = true;
            await CargarEmpleadosAsync();
            IsRefreshing = false;
        });
    }
}