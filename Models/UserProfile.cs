using System; //Funcionalidades basicas del sistema


namespace Actividad.Models
{
    internal class UserProfile //Clase que representa el perfil de usuario
    {
        //Nombre de usuario
        public string Name { get; set; }

        //Edad del usuario
        public int Age { get; set; }

        //Descripcion del usuario
        public string Desciption { get; set; }

        //IImagen de perfil del usuario
        public string ProfileImage { get; set; }
    }
}
