using Microsoft.Maui.Controls; // Importa las clases necesarias para crear la interfaz de usuario en MAUI
using Actividad.ViewModels; // Importa el ViewModel para el perfil de usuario

namespace Actividad.Views
{
    // Declaración de la clase MainPage que hereda de ContentPage, representa la página principal de la aplicación
    public partial class MainPage : ContentPage
    {
        //constructor que inicializa la página y su contenido
        public MainPage()
        {
            //Inicializa los componentes de la página, como los controles definidos en el archivo XAML
            InitializeComponent();
        }
    }
}
