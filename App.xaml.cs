using Microsoft.Extensions.DependencyInjection;

namespace Actividad
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //Define cuál será la página principal de la aplicación
            MainPage = new Actividad.Views.MainPage();
        }
    }
}