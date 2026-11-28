using Restaurante.Datos.Entidades;
using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administración.Productos
{
    public partial class FrmNuevoProducto : Form
    {
        private readonly ProductosService _productosService = new ProductosService();
        private readonly CategoriaServiciocs _categoriasService = new CategoriaServiciocs();
        public FrmNuevoProducto()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Nombre = textBox1.Text.Trim(),
                PVP = nudPVP.Value,
                Costo_Fabricacion = nudPC.Value,
                CategoriasId = (int)cmdCategoria.SelectedValue
            };
            try
            {
                if (_productosService.insertar(producto))
                {
                    MessageBox.Show("Producto guardado correctamente");
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Ocurrio un error al guardar");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error al guardar: " + ex.Message);
            }
            {

            }

        }

        private void FrmNuevoProducto_Load(object sender, EventArgs e)
        {
            cmdCategoria.DataSource = _categoriasService.todos();
            cmdCategoria.ValueMember = "Id";
            cmdCategoria.DisplayMember = "detalle";
        }

        private void cmdCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
