using System;
using System.Windows.Input;
using System.ComponentModel;
using Actividad.Models;

namespace Actividad.ViewModels
{
    internal class ProfileViewModel : INotifyPropertyChanged
    {
        private UserProfile _user;

        public UserProfile User
        {
            get => _user;
            set 
            { 
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }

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

        public ICommand SaveCommand { get; }
        public ICommand ChangePhotoCommand { get; }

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

        private void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(User.Name))
            {
                App.Current.MainPage.DisplayAlert("Error", "El nombre no puede estar vacio.", "OK");
                return;
            }

            App.Current.MainPage.DisplayAlert("Guardado", "Perfil actualizado correctamente", "OK");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
