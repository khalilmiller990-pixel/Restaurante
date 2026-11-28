namespace Restaurante
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            btnRoles = new Button();
            btnUsuarios = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(60, 55);
            button1.Name = "button1";
            button1.Size = new Size(220, 42);
            button1.TabIndex = 0;
            button1.Text = "Administrar productos";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnRoles
            // 
            btnRoles.Location = new Point(60, 115);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(220, 42);
            btnRoles.TabIndex = 1;
            btnRoles.Text = "Administrar roles";
            btnRoles.UseVisualStyleBackColor = true;
            btnRoles.Click += btnRoles_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Location = new Point(60, 175);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(220, 42);
            btnUsuarios.TabIndex = 2;
            btnUsuarios.Text = "Administrar usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 275);
            Controls.Add(btnUsuarios);
            Controls.Add(btnRoles);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Administración del restaurante";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnRoles;
        private Button btnUsuarios;
    }
}
