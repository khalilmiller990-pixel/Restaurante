using System.ComponentModel.DataAnnotations;

namespace Restaurante.Datos.Entidades
{
    /// <summary>Representa una cuenta de usuario y su rol asociado.</summary>
    public class Usuario
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, MaxLength(254), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string ContrasenaHash { get; set; } = string.Empty;

        public int RolId { get; set; }

        public Rol Rol { get; set; } = null!;
    }
}
