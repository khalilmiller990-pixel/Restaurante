using System.Net.Mail;
using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administración
{
    /// <summary>Pantalla para consultar y administrar usuarios y sus roles.</summary>
    public class FrmUsuarios : Form
    {
        private readonly UsuariosService _usuariosService = new();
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
        private readonly TextBox _txtNombreUsuario = new() { Width = 130, MaxLength = 50 };
        private readonly TextBox _txtNombreCompleto = new() { Width = 150, MaxLength = 120 };
        private readonly TextBox _txtCorreo = new() { Width = 170, MaxLength = 254 };
        private readonly TextBox _txtContrasena = new() { Width = 130, MaxLength = 128, UseSystemPasswordChar = true };
        private readonly ComboBox _cmbRol = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button _btnGuardar = new() { Text = "Guardar", AutoSize = true };
        private List<Usuario> _usuarios = new();
        private int _usuarioId;

        public FrmUsuarios()
        {
            Text = "Administración de usuarios";
            Width = 1050;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;

            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 8 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreUsuario", HeaderText = "Usuario", FillWeight = 16 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreCompleto", HeaderText = "Nombre completo", FillWeight = 25 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Correo", HeaderText = "Correo", FillWeight = 28 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreRol", HeaderText = "Rol", FillWeight = 18 });

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 95,
                Padding = new Padding(8),
                WrapContents = true
            };
            AgregarCampo(panel, "Usuario", _txtNombreUsuario);
            AgregarCampo(panel, "Nombre completo", _txtNombreCompleto);
            AgregarCampo(panel, "Correo", _txtCorreo);
            AgregarCampo(panel, "Contraseña*", _txtContrasena);
            AgregarCampo(panel, "Rol", _cmbRol);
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
            Load += (_, _) => CargarDatos();
        }

        private static void AgregarCampo(FlowLayoutPanel panel, string etiqueta, Control control)
        {
            var contenedor = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(4)
            };
            contenedor.Controls.Add(new Label { Text = etiqueta, AutoSize = true });
            contenedor.Controls.Add(control);
            panel.Controls.Add(contenedor);
        }

        private void CargarDatos()
        {
            try
            {
                _usuarios = _usuariosService.Todos();
                _grid.DataSource = _usuarios.Select(usuario => new
                {
                    usuario.Id,
                    usuario.NombreUsuario,
                    usuario.NombreCompleto,
                    usuario.Correo,
                    NombreRol = usuario.Rol.Nombre
                }).ToList();

                _cmbRol.DataSource = _rolesService.Todos();
                _cmbRol.DisplayMember = nameof(Rol.Nombre);
                _cmbRol.ValueMember = nameof(Rol.Id);
                _grid.ClearSelection();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los usuarios: {ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionCambiada(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow is null || _grid.CurrentRow.Cells["Id"].Value is not int id)
            {
                return;
            }

            var usuario = _usuarios.FirstOrDefault(item => item.Id == id);
            if (usuario is null)
            {
                return;
            }

            _usuarioId = usuario.Id;
            _txtNombreUsuario.Text = usuario.NombreUsuario;
            _txtNombreCompleto.Text = usuario.NombreCompleto;
            _txtCorreo.Text = usuario.Correo;
            _txtContrasena.Clear();
            _cmbRol.SelectedValue = usuario.RolId;
            _btnGuardar.Text = "Actualizar";
        }

        private void Guardar(object? sender, EventArgs e)
        {
            string nombreUsuario = _txtNombreUsuario.Text.Trim();
            string nombreCompleto = _txtNombreCompleto.Text.Trim();
            string correo = _txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(nombreCompleto) ||
                string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Complete usuario, nombre completo y correo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!string.Equals(new MailAddress(correo).Address, correo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Ingrese un correo electrónico válido.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtCorreo.Focus();
                    return;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese un correo electrónico válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCorreo.Focus();
                return;
            }

            if (_cmbRol.SelectedValue is not int rolId)
            {
                MessageBox.Show("Primero debe crear y seleccionar un rol.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_usuarioId == 0 && string.IsNullOrWhiteSpace(_txtContrasena.Text))
            {
                MessageBox.Show("Ingrese una contraseña para el usuario nuevo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtContrasena.Focus();
                return;
            }

            try
            {
                var usuario = new Usuario
                {
                    Id = _usuarioId,
                    NombreUsuario = nombreUsuario,
                    NombreCompleto = nombreCompleto,
                    Correo = correo,
                    RolId = rolId
                };
                _usuariosService.Guardar(usuario, _txtContrasena.Text);
                MessageBox.Show(_usuarioId == 0 ? "Usuario creado correctamente." : "Usuario actualizado correctamente.",
                    "Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar el usuario: {ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Eliminar(object? sender, EventArgs e)
        {
            if (_usuarioId == 0)
            {
                MessageBox.Show("Seleccione un usuario para eliminar.", "Usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar el usuario seleccionado?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!_usuariosService.Eliminar(_usuarioId))
                {
                    MessageBox.Show("El usuario ya no existe.", "Usuarios",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Usuario eliminado correctamente.", "Usuarios",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el usuario: {ex.GetBaseException().Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            _usuarioId = 0;
            _txtNombreUsuario.Clear();
            _txtNombreCompleto.Clear();
            _txtCorreo.Clear();
            _txtContrasena.Clear();
            if (_cmbRol.Items.Count > 0)
            {
                _cmbRol.SelectedIndex = 0;
            }
            _btnGuardar.Text = "Guardar";
        }
    }
}
