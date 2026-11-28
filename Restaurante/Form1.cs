namespace Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var frm = new Presentacion.Administración.Productos.FrmListaProductos();
            frm.ShowDialog(this);
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            using var frm = new Presentacion.Administración.FrmRoles();
            frm.ShowDialog(this);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            using var frm = new Presentacion.Administración.FrmUsuarios();
            frm.ShowDialog(this);
        }
    }
}
