using System.ComponentModel.DataAnnotations;

namespace JwtApp.Models
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        public string UserName { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "El email es requerido")]
        public string Email { get; set; }


        [Required(ErrorMessage = "La contraseña es requerida")]
        public string Password { get; set; }
    }
}
