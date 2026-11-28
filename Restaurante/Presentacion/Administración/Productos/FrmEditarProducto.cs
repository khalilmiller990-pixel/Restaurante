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
    public partial class FrmEditarProducto : Form
    {
        int _id = 0;
        private readonly ProductosService _productosService = new ProductosService();
        public FrmEditarProducto(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Producto
            {
                Id = _id,
                Nombre = txtNombre.Text.Trim(),
                PVP = nudPVP.Value,
                Costo_Fabricacion = nudPC.Value
            };
            try
            {
                if (await _productosService.editar(producto))
                {
                    MessageBox.Show("Producto guardado correctamente");
                    this.DialogResult = DialogResult.OK;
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

        private void FrmEditarProducto_Load(object sender, EventArgs e)
        {
            var producto = _productosService.uno(_id);
            txtNombre.Text = producto.Nombre;
            nudPVP.Value = producto.PVP;
            nudPC.Value = producto.Costo_Fabricacion;
        }
    }
}
