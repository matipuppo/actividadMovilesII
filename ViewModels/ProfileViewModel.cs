using System;
using System.Windows.Input;             // Permite usar comandos (ICommand)
using System.ComponentModel;            // Implementa INotifyPropertyChanged para notificar cambios en las propiedades
using Actividad.Models;                 // Importa el modelo UserProfile 

namespace Actividad.ViewModels
{
    // ViewModel para el perfil de usuario, implementa INotifyPropertyChanged para actualizar la UI cuando cambian las propiedades
    internal class ProfileViewModel : INotifyPropertyChanged
    {
        // Intancia del modelo UserProfile que representa los datos del usuario
        private UserProfile _user;

        // Propiedad pública para acceder al modelo UserProfile, notifica cambios cuando se actualiza
        public UserProfile User
        {
            get => _user;
            set 
            { 
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }

        // Propiedades que exponen los datos del nombre, edad, descripción e imagen de perfil del usuario
        // notifican cambios cuando se actualizan
        public string Name
        { 
            get => User.Name;
            set 
            {
                if (User.Name != value)
                {
                    User.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }

        }

        public int Age
        {
            get => User.Age;
            set
            {
                if (User.Age != value)
                {
                    User.Age = value;
                    OnPropertyChanged(nameof(Age));
                }
            }
        }

        public string Description
        {
            get => User.Desciption;
            set
            {
                if (User.Desciption != value)
                {
                    User.Desciption = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string ProfileImage
        {
            get => User.ProfileImage;
            set
            {
                if (User.ProfileImage != value)
                {
                    User.ProfileImage = value;
                    OnPropertyChanged(nameof(ProfileImage));
                }
            }
        }

        // Comandos para guardar el perfil y cambiar la foto de perfil
        public ICommand SaveCommand { get; }
        public ICommand ChangePhotoCommand { get; }


        // Constructor que inicializa el perfil de usuario con datos de prueba
        // y asigna los comandos a sus métodos correspondientes
        public ProfileViewModel()
        {
            User = new UserProfile
            {
                Name = "John Doe",
                Age = 30,
                Desciption = "Alumno para prueba",
                ProfileImage = "usuario.png"
            };
            SaveCommand = new Command(SaveProfile);
            ChangePhotoCommand = new Command(ChangePhoto);
        }

        // Método asíncrono para cambiar la foto de perfil, utiliza FilePicker para seleccionar una imagen
        private async void ChangePhoto()
        { 
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Selecciona una imagen de perfil"
            });

            if (result != null) 
            {
                ProfileImage = result.FullPath;
            }
        }

        // Método para guardar el perfil,
        // muestra una alerta si el nombre está vacío o confirma que el perfil se ha actualizado
        private void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(User.Name))
            {
                App.Current.MainPage.DisplayAlert("Error", "El nombre no puede estar vacio.", "OK");
                return;
            }

            App.Current.MainPage.DisplayAlert("Guardado", "Perfil actualizado correctamente", "OK");
        }

        // Evento para notificar cambios en las propiedades, necesario para actualizar la UI
        public event PropertyChangedEventHandler PropertyChanged;

        // Método para invocar el evento PropertyChanged, se llama cada vez que una propiedad cambia
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
