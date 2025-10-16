namespace TRABAJO_ESTRUCTURA
{
    partial class VisualizacionIncidencias_en_proceso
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
            dgv_ListaAtendiendose = new DataGridView();
            menuStrip1 = new MenuStrip();
            aCTUALIZARToolStripMenuItem = new ToolStripMenuItem();
            fINALIZARCASOToolStripMenuItem = new ToolStripMenuItem();
            sALIRToolStripMenuItem = new ToolStripMenuItem();
            vOLVERToolStripMenuItem = new ToolStripMenuItem();
            lbl_VisualizarReportes = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_ListaAtendiendose).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_ListaAtendiendose
            // 
            dgv_ListaAtendiendose.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_ListaAtendiendose.Location = new Point(33, 62);
            dgv_ListaAtendiendose.Name = "dgv_ListaAtendiendose";
            dgv_ListaAtendiendose.Size = new Size(757, 299);
            dgv_ListaAtendiendose.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { aCTUALIZARToolStripMenuItem, fINALIZARCASOToolStripMenuItem, sALIRToolStripMenuItem, vOLVERToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(862, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // aCTUALIZARToolStripMenuItem
            // 
            aCTUALIZARToolStripMenuItem.Name = "aCTUALIZARToolStripMenuItem";
            aCTUALIZARToolStripMenuItem.Size = new Size(89, 20);
            aCTUALIZARToolStripMenuItem.Text = "ACTUALIZAR";
            aCTUALIZARToolStripMenuItem.Click += aCTUALIZARToolStripMenuItem_Click;
            // 
            // fINALIZARCASOToolStripMenuItem
            // 
            fINALIZARCASOToolStripMenuItem.Name = "fINALIZARCASOToolStripMenuItem";
            fINALIZARCASOToolStripMenuItem.Size = new Size(110, 20);
            fINALIZARCASOToolStripMenuItem.Text = "FINALIZAR CASO";
            fINALIZARCASOToolStripMenuItem.Click += fINALIZARCASOToolStripMenuItem_Click;
            // 
            // sALIRToolStripMenuItem
            // 
            sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            sALIRToolStripMenuItem.Size = new Size(49, 20);
            sALIRToolStripMenuItem.Text = "SALIR";
            sALIRToolStripMenuItem.Click += sALIRToolStripMenuItem_Click;
            // 
            // vOLVERToolStripMenuItem
            // 
            vOLVERToolStripMenuItem.Name = "vOLVERToolStripMenuItem";
            vOLVERToolStripMenuItem.Size = new Size(60, 20);
            vOLVERToolStripMenuItem.Text = "VOLVER";
            vOLVERToolStripMenuItem.Click += vOLVERToolStripMenuItem_Click;
            // 
            // lbl_VisualizarReportes
            // 
            lbl_VisualizarReportes.AutoSize = true;
            lbl_VisualizarReportes.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lbl_VisualizarReportes.Location = new Point(584, 433);
            lbl_VisualizarReportes.Name = "lbl_VisualizarReportes";
            lbl_VisualizarReportes.Size = new Size(266, 25);
            lbl_VisualizarReportes.TabIndex = 2;
            lbl_VisualizarReportes.Text = "Visualizar Reportes Finalizados";
            // 
            // VisualizacionIncidencias_en_proceso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 497);
            Controls.Add(lbl_VisualizarReportes);
            Controls.Add(dgv_ListaAtendiendose);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "VisualizacionIncidencias_en_proceso";
            Text = "VisualizacionIncidencias_en_proceso";
            ((System.ComponentModel.ISupportInitialize)dgv_ListaAtendiendose).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_ListaAtendiendose;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem aCTUALIZARToolStripMenuItem;
        private ToolStripMenuItem fINALIZARCASOToolStripMenuItem;
        private ToolStripMenuItem sALIRToolStripMenuItem;
        private ToolStripMenuItem vOLVERToolStripMenuItem;
        private Label lbl_VisualizarReportes;
    }
}