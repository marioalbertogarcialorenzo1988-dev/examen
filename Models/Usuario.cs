using System.ComponentModel.DataAnnotations;

namespace examenEY.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido paterno es requerido")]
        public string ApellidoPaterno { get; set; }

        public string ApellidoMaterno { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        public string UsuarioNombre { get; set; }

        [Required(ErrorMessage = "El password es requerido")]
        [MinLength(14, ErrorMessage = "Debe tener mínimo 14 caracteres")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
        ErrorMessage = "Debe tener mayúscula, minúscula, número y carácter especial")]
        public string Password { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El estatus es requerido")]
        public string Estatus { get; set; }

        [Required]
        public DateTime FechaAlta { get; set; }

        public DateTime? FechaModificacion { get; set; }
    }
}
