using System.ComponentModel.DataAnnotations;

namespace Restaurante.Datos.Entidades
{
    /// <summary>Representa un rol asignable a los usuarios del sistema.</summary>
    public class Rol
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
