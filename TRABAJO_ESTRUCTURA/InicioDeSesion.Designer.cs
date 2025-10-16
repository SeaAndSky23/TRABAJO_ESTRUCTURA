namespace TRABAJO_ESTRUCTURA
{
    partial class InicioDeSesion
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
            btIniciarSesion = new Button();
            TbDNI = new TextBox();
            tbNombre = new TextBox();
            lblDni = new Label();
            lblNombre = new Label();
            SuspendLayout();
            // 
            // btIniciarSesion
            // 
            btIniciarSesion.Location = new Point(406, 283);
            btIniciarSesion.Name = "btIniciarSesion";
            btIniciarSesion.Size = new Size(128, 37);
            btIniciarSesion.TabIndex = 9;
            btIniciarSesion.Text = "Iniciar Sesión";
            btIniciarSesion.UseVisualStyleBackColor = true;
            btIniciarSesion.Click += btIniciarSesion_Click;
            // 
            // TbDNI
            // 
            TbDNI.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TbDNI.Location = new Point(451, 197);
            TbDNI.Name = "TbDNI";
            TbDNI.Size = new Size(196, 39);
            TbDNI.TabIndex = 8;
            TbDNI.TextChanged += TbDNI_TextChanged;
            // 
            // tbNombre
            // 
            tbNombre.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNombre.Location = new Point(451, 131);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(196, 39);
            tbNombre.TabIndex = 7;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDni.Location = new Point(344, 196);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(76, 37);
            lblDni.TabIndex = 6;
            lblDni.Text = "DNI: ";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(154, 130);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(266, 37);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombres Completos: ";
            // 
            // InicioDeSesion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btIniciarSesion);
            Controls.Add(TbDNI);
            Controls.Add(tbNombre);
            Controls.Add(lblDni);
            Controls.Add(lblNombre);
            Name = "InicioDeSesion";
            Text = "InicioDeSesion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btIniciarSesion;
        private TextBox TbDNI;
        private TextBox tbNombre;
        private Label lblDni;
        private Label lblNombre;
    }
}