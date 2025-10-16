namespace TRABAJO_ESTRUCTURA
{
    partial class RegistrodeInicidencia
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
            lb_Bienvenida = new Label();
            label1 = new Label();
            lb_TipoProblema = new Label();
            lb_DescripcionProblema = new Label();
            lb_Ubicacion = new Label();
            label5 = new Label();
            cb_TipoIncidencia = new ComboBox();
            tb_DescripcionProblema = new TextBox();
            tb_Ubicacion = new TextBox();
            bt_EnviarReporte = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lb_Bienvenida
            // 
            lb_Bienvenida.AutoSize = true;
            lb_Bienvenida.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lb_Bienvenida.Location = new Point(56, 28);
            lb_Bienvenida.Name = "lb_Bienvenida";
            lb_Bienvenida.Size = new Size(89, 37);
            lb_Bienvenida.TabIndex = 0;
            lb_Bienvenida.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(56, 80);
            label1.Name = "label1";
            label1.Size = new Size(360, 37);
            label1.TabIndex = 1;
            label1.Text = "Porfavor registra el problema";
            // 
            // lb_TipoProblema
            // 
            lb_TipoProblema.AutoSize = true;
            lb_TipoProblema.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lb_TipoProblema.Location = new Point(66, 141);
            lb_TipoProblema.Name = "lb_TipoProblema";
            lb_TipoProblema.Size = new Size(162, 25);
            lb_TipoProblema.TabIndex = 2;
            lb_TipoProblema.Text = "Tipo de Incidencia:";
            // 
            // lb_DescripcionProblema
            // 
            lb_DescripcionProblema.AutoSize = true;
            lb_DescripcionProblema.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lb_DescripcionProblema.Location = new Point(66, 191);
            lb_DescripcionProblema.Name = "lb_DescripcionProblema";
            lb_DescripcionProblema.Size = new Size(227, 25);
            lb_DescripcionProblema.TabIndex = 3;
            lb_DescripcionProblema.Text = "Descripción del problema: ";
            // 
            // lb_Ubicacion
            // 
            lb_Ubicacion.AutoSize = true;
            lb_Ubicacion.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lb_Ubicacion.Location = new Point(66, 242);
            lb_Ubicacion.Name = "lb_Ubicacion";
            lb_Ubicacion.Size = new Size(351, 25);
            lb_Ubicacion.TabIndex = 4;
            lb_Ubicacion.Text = "Ubicación (distrito, dirección y referencia: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(107, 227);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 5;
            // 
            // cb_TipoIncidencia
            // 
            cb_TipoIncidencia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cb_TipoIncidencia.FormattingEnabled = true;
            cb_TipoIncidencia.Items.AddRange(new object[] { "Robo", "Accidente", "Sospecha", "Disturbios", "Embotellamiento" });
            cb_TipoIncidencia.Location = new Point(437, 141);
            cb_TipoIncidencia.Name = "cb_TipoIncidencia";
            cb_TipoIncidencia.Size = new Size(222, 29);
            cb_TipoIncidencia.TabIndex = 6;
            // 
            // tb_DescripcionProblema
            // 
            tb_DescripcionProblema.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            tb_DescripcionProblema.Location = new Point(437, 200);
            tb_DescripcionProblema.Multiline = true;
            tb_DescripcionProblema.Name = "tb_DescripcionProblema";
            tb_DescripcionProblema.Size = new Size(222, 23);
            tb_DescripcionProblema.TabIndex = 7;
            // 
            // tb_Ubicacion
            // 
            tb_Ubicacion.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            tb_Ubicacion.Location = new Point(437, 242);
            tb_Ubicacion.Multiline = true;
            tb_Ubicacion.Name = "tb_Ubicacion";
            tb_Ubicacion.Size = new Size(222, 23);
            tb_Ubicacion.TabIndex = 8;
            // 
            // bt_EnviarReporte
            // 
            bt_EnviarReporte.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            bt_EnviarReporte.Location = new Point(293, 310);
            bt_EnviarReporte.Name = "bt_EnviarReporte";
            bt_EnviarReporte.Size = new Size(185, 52);
            bt_EnviarReporte.TabIndex = 9;
            bt_EnviarReporte.Text = "Enviar reporte";
            bt_EnviarReporte.UseVisualStyleBackColor = true;
            bt_EnviarReporte.Click += bt_EnviarReporte_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(648, 397);
            button1.Name = "button1";
            button1.Size = new Size(127, 32);
            button1.TabIndex = 10;
            button1.Text = "Volver al inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // RegistrodeInicidencia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(bt_EnviarReporte);
            Controls.Add(tb_Ubicacion);
            Controls.Add(tb_DescripcionProblema);
            Controls.Add(cb_TipoIncidencia);
            Controls.Add(label5);
            Controls.Add(lb_Ubicacion);
            Controls.Add(lb_DescripcionProblema);
            Controls.Add(lb_TipoProblema);
            Controls.Add(label1);
            Controls.Add(lb_Bienvenida);
            Name = "RegistrodeInicidencia";
            Text = "RegistrodeInicidencia";
            Load += RegistrodeInicidencia_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_Bienvenida;
        private Label label1;
        private Label lb_TipoProblema;
        private Label lb_DescripcionProblema;
        private Label lb_Ubicacion;
        private Label label5;
        private ComboBox cb_TipoIncidencia;
        private TextBox tb_DescripcionProblema;
        private TextBox tb_Ubicacion;
        private Button bt_EnviarReporte;
        private Button button1;
    }
}