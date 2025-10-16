namespace TRABAJO_ESTRUCTURA
{
    partial class RegistroUsuario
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
            lblNombre = new Label();
            lblDni = new Label();
            tbNombre = new TextBox();
            TbDNI = new TextBox();
            btRegistrar = new Button();
            lblTelefono = new Label();
            tbTelefono = new TextBox();
            lblVerificacion = new Label();
            tbVerificacion = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(59, 101);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(266, 37);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombres Completos: ";
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDni.Location = new Point(249, 167);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(76, 37);
            lblDni.TabIndex = 1;
            lblDni.Text = "DNI: ";
            // 
            // tbNombre
            // 
            tbNombre.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNombre.Location = new Point(356, 102);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(196, 39);
            tbNombre.TabIndex = 2;
            // 
            // TbDNI
            // 
            TbDNI.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TbDNI.Location = new Point(356, 168);
            TbDNI.Name = "TbDNI";
            TbDNI.Size = new Size(196, 39);
            TbDNI.TabIndex = 3;
            // 
            // btRegistrar
            // 
            btRegistrar.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btRegistrar.Location = new Point(281, 351);
            btRegistrar.Name = "btRegistrar";
            btRegistrar.Size = new Size(190, 46);
            btRegistrar.TabIndex = 4;
            btRegistrar.Text = "Registrar";
            btRegistrar.UseVisualStyleBackColor = true;
            btRegistrar.Click += btRegistrar_Click;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(176, 227);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(149, 37);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "TELÉFONO:";
            // 
            // tbTelefono
            // 
            tbTelefono.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbTelefono.Location = new Point(356, 228);
            tbTelefono.Name = "tbTelefono";
            tbTelefono.Size = new Size(196, 39);
            tbTelefono.TabIndex = 6;
            // 
            // lblVerificacion
            // 
            lblVerificacion.AutoSize = true;
            lblVerificacion.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblVerificacion.Location = new Point(172, 289);
            lblVerificacion.Name = "lblVerificacion";
            lblVerificacion.Size = new Size(153, 37);
            lblVerificacion.TabIndex = 7;
            lblVerificacion.Text = "Verficación:";
            // 
            // tbVerificacion
            // 
            tbVerificacion.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbVerificacion.Location = new Point(356, 290);
            tbVerificacion.Name = "tbVerificacion";
            tbVerificacion.Size = new Size(196, 39);
            tbVerificacion.TabIndex = 8;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(642, 401);
            button1.Name = "button1";
            button1.Size = new Size(137, 37);
            button1.TabIndex = 9;
            button1.Text = "Volver al inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // RegistroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(tbVerificacion);
            Controls.Add(lblVerificacion);
            Controls.Add(tbTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(btRegistrar);
            Controls.Add(TbDNI);
            Controls.Add(tbNombre);
            Controls.Add(lblDni);
            Controls.Add(lblNombre);
            Name = "RegistroUsuario";
            Text = "RegistroUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblDni;
        private TextBox tbNombre;
        private TextBox TbDNI;
        private Button btRegistrar;
        private Label lblTelefono;
        private TextBox tbTelefono;
        private Label lblVerificacion;
        private TextBox tbVerificacion;
        private Button button1;
    }
}