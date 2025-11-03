namespace GestionEmpleados
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Pages.MainPage())
            {
                BarBackgroundColor = Color.FromArgb("#2196F3"),
                BarTextColor = Colors.White
            };
        }
    }
}