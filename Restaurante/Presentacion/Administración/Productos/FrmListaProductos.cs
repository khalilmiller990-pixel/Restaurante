using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Restaurante.Datos.Entidades;
using System.Diagnostics.Eventing.Reader;

namespace Restaurante.Presentacion.Administración.Productos
{
    public partial class FrmListaProductos : Form
    {

        public readonly ProductosService _productos = new ProductosService();
        public FrmListaProductos()
        {
            InitializeComponent();
        }

        private void FrmListaProductos_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            cargalista();
        }

        public void cargalista()
        {

            lstListaProductos.DataSource = null;
            lstListaProductos.Items.Clear();

            lstListaProductos.DataSource = new BindingList<Producto>(_productos.Todos());
            lstListaProductos.ValueMember = "Id";
            lstListaProductos.DisplayMember = "Nombre";
            lstListaProductos.Refresh();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new FrmNuevoProducto();
            frmNuevo.ShowDialog();
            cargalista();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstListaProductos.SelectedIndex == -1) return;
            var frmEditar = new FrmEditarProducto((int)lstListaProductos.SelectedValue);
            frmEditar.ShowDialog();
            cargalista();
        }

        private void FrmListaProductos_Activated(object sender, EventArgs e)
        {
            cargalista();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstListaProductos.SelectedItem is not Producto producto)
            {
                MessageBox.Show("Seleccione un producto.", "Productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            DialogResult mensaje = MessageBox.Show(
                "¿Está seguro de que desea eliminar el producto?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (mensaje == DialogResult.Yes)
            {
                if (_productos.eliminar(producto))
                {
                    MessageBox.Show("Producto eliminado correctamente", "Productos",
                        MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    cargalista();
                }
                else
                {
                    MessageBox.Show("Ocurrió un error al eliminar el producto", "Productos",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Productos", "El usuario cancelo el borrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            }
        }
    }




