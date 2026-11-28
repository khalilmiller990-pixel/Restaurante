namespace Restaurante.Presentacion.Administración.Productos
{
    partial class FrmListaProductos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNuevo = new Button();
            label1 = new Label();
            lstListaProductos = new ListBox();
            btnEditar = new Button();
            btnEliminar = new Button();
            SuspendLayout();
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(29, 395);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(105, 48);
            btnNuevo.TabIndex = 0;
            btnNuevo.Tag = "";
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(140, 28);
            label1.Name = "label1";
            label1.Size = new Size(157, 22);
            label1.TabIndex = 1;
            label1.Text = "Lista de Productos";
            label1.Click += label1_Click;
            // 
            // lstListaProductos
            // 
            lstListaProductos.FormattingEnabled = true;
            lstListaProductos.Location = new Point(12, 89);
            lstListaProductos.Name = "lstListaProductos";
            lstListaProductos.Size = new Size(405, 290);
            lstListaProductos.TabIndex = 2;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(140, 395);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(105, 48);
            btnEditar.TabIndex = 3;
            btnEditar.Tag = "";
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(251, 395);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(99, 48);
            btnEliminar.TabIndex = 4;
            btnEliminar.Tag = "";
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FrmListaProductos
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 493);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(lstListaProductos);
            Controls.Add(label1);
            Controls.Add(btnNuevo);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmListaProductos";
            Text = "Productos";
            Activated += FrmListaProductos_Activated;
            Load += FrmListaProductos_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btnNuevo;
        private Label label1;
        private ListBox lstListaProductos;
        private Button btnEditar;
        private Button Editar;
        private Button btnEliminar;
    }
}