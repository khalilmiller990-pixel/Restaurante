using Restaurante.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurante.Negocio
{
    public class ProductosService
    {
        private readonly Datos.RestauranteDbContext _dbContex = new Datos.RestauranteDbContext();
        public List<Datos.Entidades.Producto> Todos()
        {
            return _dbContex.Productos.OrderBy(p => p.Nombre).ToList();
        }
        public Producto uno(int id)
        {
            return _dbContex.Productos.FirstOrDefault(p => p.Id == id);
        }
        public bool insertar(Producto producto)
        {
            try
            {
                _dbContex.Productos.Add(producto);
                _dbContex.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
          public async Task<bool> editar(Producto producto)
          {
              try
              {
                  var productoExistente = await _dbContex.Productos
                      .FirstOrDefaultAsync(p => p.Id == producto.Id);

                  if (productoExistente is null)
                  {
                      return false;
                  }

                  _dbContex.Entry(productoExistente).CurrentValues.SetValues(producto);
                  await _dbContex.SaveChangesAsync();
                  return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool eliminar(Producto producto)
        {
            try
            {
                if (producto is null)
                {
                    return false;
                }

                var pro = _dbContex.Productos.FirstOrDefault(p => p.Id == producto.Id);
                if (pro is null)
                {
                    return false;
                }

                _dbContex.Productos.Remove(pro);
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



