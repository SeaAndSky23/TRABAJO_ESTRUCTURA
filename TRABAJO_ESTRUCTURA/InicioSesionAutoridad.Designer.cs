namespace TRABAJO_ESTRUCTURA
{
    partial class InicioSesionAutoridad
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
            this.btIngresar_autoridad = new Button();
            tbCodigo_autoridad = new TextBox();
            lblNombre_autoridad = new Label();
            SuspendLayout();
            // 
            // btIngresar_autoridad
            // 
            this.btIngresar_autoridad.Location = new Point(416, 259);
            this.btIngresar_autoridad.Name = "btIngresar_autoridad";
            this.btIngresar_autoridad.Size = new Size(128, 37);
            this.btIngresar_autoridad.TabIndex = 14;
            this.btIngresar_autoridad.Text = "Ingresar";
            this.btIngresar_autoridad.UseVisualStyleBackColor = true;
            this.btIngresar_autoridad.Click += this.btIngresar_autoridad_Click;
            // 
            // tbCodigo_autoridad
            // 
            tbCodigo_autoridad.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbCodigo_autoridad.Location = new Point(507, 164);
            tbCodigo_autoridad.Name = "tbCodigo_autoridad";
            tbCodigo_autoridad.Size = new Size(196, 39);
            tbCodigo_autoridad.TabIndex = 12;
            // 
            // lblNombre_autoridad
            // 
            lblNombre_autoridad.AutoSize = true;
            lblNombre_autoridad.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre_autoridad.Location = new Point(235, 163);
            lblNombre_autoridad.Name = "lblNombre_autoridad";
            lblNombre_autoridad.Size = new Size(232, 37);
            lblNombre_autoridad.TabIndex = 10;
            lblNombre_autoridad.Text = "Codigo de Ingreso:";
            lblNombre_autoridad.Click += lblNombre_Click;
            // 
            // InicioSesionAutoridad
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 517);
            Controls.Add(this.btIngresar_autoridad);
            Controls.Add(tbCodigo_autoridad);
            Controls.Add(lblNombre_autoridad);
            Name = "InicioSesionAutoridad";
            Text = "InicioSesionAutoridad";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btIniciarSesion_autoridad;
        private TextBox TbDNI_autoridad;
        private Button btIngresar_autoridad;
        private TextBox tbCodigo_autoridad;
        private Label lblDni_autoridad;
        private Label lblNombre_autoridad;
    }
}