using Microsoft.Extensions.DependencyInjection;

namespace Actividad
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new Actividad.Views.MainPage();
        }
    }
}