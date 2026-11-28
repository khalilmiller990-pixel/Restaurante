namespace Restaurante.Presentacion.Administración.Productos
{
    partial class FrmEditarProducto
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
            btnGuardar = new Button();
            buttonSalir = new Button();
            label1 = new Label();
            txtNombre = new TextBox();
            nudPC = new NumericUpDown();
            nudPVP = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPVP).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(40, 439);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(105, 48);
            btnGuardar.TabIndex = 2;
            btnGuardar.Tag = "";
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.TopCenter;
            btnGuardar.UseCompatibleTextRendering = true;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // buttonSalir
            // 
            buttonSalir.Location = new Point(170, 439);
            buttonSalir.Name = "buttonSalir";
            buttonSalir.Size = new Size(105, 48);
            buttonSalir.TabIndex = 3;
            buttonSalir.Tag = "";
            buttonSalir.Text = "Salir";
            buttonSalir.UseCompatibleTextRendering = true;
            buttonSalir.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 9);
            label1.Name = "label1";
            label1.Size = new Size(173, 37);
            label1.TabIndex = 4;
            label1.Text = "Editar Producto";
            label1.UseCompatibleTextRendering = true;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.ScrollBar;
            txtNombre.Location = new Point(40, 132);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(263, 39);
            txtNombre.TabIndex = 5;
            // 
            // nudPC
            // 
            nudPC.DecimalPlaces = 2;
            nudPC.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            nudPC.Location = new Point(40, 361);
            nudPC.Name = "nudPC";
            nudPC.Size = new Size(150, 39);
            nudPC.TabIndex = 8;
            // 
            // nudPVP
            // 
            nudPVP.DecimalPlaces = 2;
            nudPVP.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            nudPVP.Location = new Point(40, 246);
            nudPVP.Name = "nudPVP";
            nudPVP.Size = new Size(150, 39);
            nudPVP.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 92);
            label2.Name = "label2";
            label2.Size = new Size(233, 37);
            label2.TabIndex = 10;
            label2.Text = "Nombre de Producto";
            label2.UseCompatibleTextRendering = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 191);
            label3.Name = "label3";
            label3.Size = new Size(50, 37);
            label3.TabIndex = 11;
            label3.Text = "PVP";
            label3.UseCompatibleTextRendering = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 310);
            label4.Name = "label4";
            label4.Size = new Size(175, 37);
            label4.TabIndex = 12;
            label4.Text = "Precio de Costo";
            label4.UseCompatibleTextRendering = true;
            // 
            // FrmEditarProducto
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 540);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nudPVP);
            Controls.Add(nudPC);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(buttonSalir);
            Controls.Add(btnGuardar);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            Name = "FrmEditarProducto";
            Text = "FrmNuevoProducto";
            Load += FrmEditarProducto_Load;
            ((System.ComponentModel.ISupportInitialize)nudPC).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPVP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNuevo;
        private Button btnGuardar;
        private Button buttonSalir;
        private Label label1;
        private TextBox txtNombre;
        private NumericUpDown numericUpDown1;
        private NumericUpDown nudPVP;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown nudPC;
    }
}
