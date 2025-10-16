namespace TRABAJO_ESTRUCTURA
{
    partial class frmINICIO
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
            label1 = new Label();
            btnRegistro = new Button();
            btnInicio = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(235, 205);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(214, 179);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(132, 41);
            btnRegistro.TabIndex = 1;
            btnRegistro.Text = "Registrarse";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(388, 179);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(142, 41);
            btnInicio.TabIndex = 2;
            btnInicio.Text = "Iniciar Sesión";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(692, 392);
            button1.Name = "button1";
            button1.Size = new Size(136, 46);
            button1.TabIndex = 3;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmINICIO
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 499);
            Controls.Add(button1);
            Controls.Add(btnInicio);
            Controls.Add(btnRegistro);
            Controls.Add(label1);
            Name = "frmINICIO";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnRegistro;
        private Button btnInicio;
        private Button button1;
    }
}
