using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administración
{
    /// <summary>Pantalla para consultar y administrar roles.</summary>
    public class FrmRoles : Form
    {
        private readonly RolesService _rolesService = new();
        private readonly DataGridView _grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        private readonly TextBox _txtNombre = new() { Width = 220, MaxLength = 80 };
        private readonly Button _btnGuardar = new() { Text = "Guardar", AutoSize = true };
        private int _rolId;

        public FrmRoles()
        {
            Text = "Administración de roles";
            Width = 650;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                FillWeight = 20
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(8),
                WrapContents = false
            };
            panel.Controls.Add(new Label { Text = "Nombre:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
            panel.Controls.Add(_txtNombre);
            panel.Controls.Add(_btnGuardar);
            var btnNuevo = new Button { Text = "Nuevo", AutoSize = true };
            var btnEliminar = new Button { Text = "Eliminar", AutoSize = true };
            panel.Controls.Add(btnNuevo);
            panel.Controls.Add(btnEliminar);

            Controls.Add(_grid);
            Controls.Add(panel);
            _grid.SelectionChanged += SeleccionCambiada;
            _btnGuardar.Click += Guardar;
            btnNuevo.Click += (_, _) => Limpiar();
            btnEliminar.Click += Eliminar;
            Load += (_, _) => CargarRoles();
        }

        private void CargarRoles()
        {
            try
            {
                _grid.DataSource = _rolesService.Todos();
                _grid.ClearSelection();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los roles: {ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionCambiada(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not Rol rol)
            {
                return;
            }

            _rolId = rol.Id;
            _txtNombre.Text = rol.Nombre;
            _btnGuardar.Text = "Actualizar";
        }

        private void Guardar(object? sender, EventArgs e)
        {
            string nombre = _txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre del rol.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }

            try
            {
                _rolesService.Guardar(new Rol { Id = _rolId, Nombre = nombre });
                MessageBox.Show(_rolId == 0 ? "Rol creado correctamente." : "Rol actualizado correctamente.",
                    "Roles", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar el rol: {ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Eliminar(object? sender, EventArgs e)
        {
            if (_rolId == 0)
            {
                MessageBox.Show("Seleccione un rol para eliminar.", "Roles",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar el rol seleccionado?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!_rolesService.Eliminar(_rolId))
                {
                    MessageBox.Show("El rol ya no existe.", "Roles",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CargarRoles();
                    return;
                }

                MessageBox.Show("Rol eliminado correctamente.", "Roles",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el rol. Compruebe que no tenga usuarios asignados.\n{ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            _rolId = 0;
            _txtNombre.Clear();
            _btnGuardar.Text = "Guardar";
        }
    }
}
