using Restaurante.Datos.Entidades;
using Restaurante.Datos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Negocio
{
    public class CategoriaServiciocs
    {
        private readonly Datos.RestauranteDbContext _dbContex = new Datos.RestauranteDbContext();

        public List<Categorias> todos()
        {
            return _dbContex.Categorias.ToList();
        }
        public bool insertar(Categorias categoria)
        {
            try
            {
                _dbContex.Categorias.Add(categoria);
                _dbContex.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
