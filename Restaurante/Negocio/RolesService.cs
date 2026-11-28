using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    /// <summary>Acceso a datos y operaciones de negocio para roles.</summary>
    public class RolesService
    {
        private readonly RestauranteDbContext _dbContext = new();

        /// <summary>Obtiene los roles ordenados por nombre.</summary>
        public List<Rol> Todos()
        {
            return _dbContext.Roles.AsNoTracking().OrderBy(rol => rol.Nombre).ToList();
        }

        /// <summary>Crea un rol cuando Id es cero; en caso contrario actualiza el existente.</summary>
        public void Guardar(Rol rol)
        {
            rol.Nombre = rol.Nombre.Trim();
            if (rol.Id == 0)
            {
                _dbContext.Roles.Add(rol);
            }
            else
            {
                var existente = _dbContext.Roles.Find(rol.Id)
                    ?? throw new InvalidOperationException("El rol ya no existe.");
                existente.Nombre = rol.Nombre;
            }

            _dbContext.SaveChanges();
        }

        /// <summary>Elimina el rol indicado. La base impide eliminar roles aún asignados.</summary>
        public bool Eliminar(int id)
        {
            var rol = _dbContext.Roles.Find(id);
            if (rol is null)
            {
                return false;
            }

            _dbContext.Roles.Remove(rol);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
