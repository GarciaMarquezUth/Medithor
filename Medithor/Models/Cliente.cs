using System.ComponentModel.DataAnnotations;

namespace MedithorCRUD.Models
{
    public class Cliente
    {
        [Key]
        public long id_cliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre / Razón Social")]
        public string? cliente { get; set; }

        [Required(ErrorMessage = "El RFC es obligatorio")]
        [StringLength(13, MinimumLength = 12, ErrorMessage = "RFC no válido")]
        public string? rfc { get; set; }

        public string? domicilio { get; set; }

        public string? telefono { get; set; }

        [EmailAddress(ErrorMessage = "Correo no válido")]
        public string? email { get; set; }

        public string? sector_industrial { get; set; }

        public DateTime fecha_registro { get; set; } = DateTime.Now;
    }
}