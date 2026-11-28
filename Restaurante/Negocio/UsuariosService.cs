using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    /// <summary>Acceso a datos y operaciones de negocio para usuarios.</summary>
    public class UsuariosService
    {
        private const int IteracionesHash = 600_000;
        private readonly RestauranteDbContext _dbContext = new();

        /// <summary>Obtiene los usuarios y su rol sin exponer los hashes de contraseña en la interfaz.</summary>
        public List<Usuario> Todos()
        {
            return _dbContext.Usuarios
                .AsNoTracking()
                .Include(usuario => usuario.Rol)
                .OrderBy(usuario => usuario.NombreUsuario)
                .ToList();
        }

        /// <summary>Crea o actualiza un usuario; una contraseña vacía conserva el hash actual.</summary>
        public void Guardar(Usuario usuario, string contrasena)
        {
            usuario.NombreUsuario = usuario.NombreUsuario.Trim();
            usuario.NombreCompleto = usuario.NombreCompleto.Trim();
            usuario.Correo = usuario.Correo.Trim();

            if (usuario.Id == 0)
            {
                if (string.IsNullOrWhiteSpace(contrasena))
                {
                    throw new ArgumentException("La contraseña es obligatoria para un usuario nuevo.");
                }

                usuario.ContrasenaHash = CrearHash(contrasena);
                _dbContext.Usuarios.Add(usuario);
            }
            else
            {
                var existente = _dbContext.Usuarios.Find(usuario.Id)
                    ?? throw new InvalidOperationException("El usuario ya no existe.");
                existente.NombreUsuario = usuario.NombreUsuario;
                existente.NombreCompleto = usuario.NombreCompleto;
                existente.Correo = usuario.Correo;
                existente.RolId = usuario.RolId;

                if (!string.IsNullOrWhiteSpace(contrasena))
                {
                    existente.ContrasenaHash = CrearHash(contrasena);
                }
            }

            _dbContext.SaveChanges();
        }

        /// <summary>Elimina el usuario indicado.</summary>
        public bool Eliminar(int id)
        {
            var usuario = _dbContext.Usuarios.Find(id);
            if (usuario is null)
            {
                return false;
            }

            _dbContext.Usuarios.Remove(usuario);
            _dbContext.SaveChanges();
            return true;
        }

        private static string CrearHash(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena, sal, IteracionesHash, HashAlgorithmName.SHA256, 32);
            return $"PBKDF2-SHA256:{IteracionesHash}:{Convert.ToBase64String(sal)}:{Convert.ToBase64String(hash)}";
        }
    }
}
