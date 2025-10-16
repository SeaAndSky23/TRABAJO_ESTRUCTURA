namespace TRABAJO_ESTRUCTURA
{
    partial class VisualizaciónInicidencias_FINALIZADAS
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
            dgv_LISTAFINALIZADOS = new DataGridView();
            menuStrip1 = new MenuStrip();
            actualizarToolStripMenuItem = new ToolStripMenuItem();
            sALIRToolStripMenuItem = new ToolStripMenuItem();
            vOLVERToolStripMenuItem = new ToolStripMenuItem();
            fINALIZARDÍAToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgv_LISTAFINALIZADOS).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_LISTAFINALIZADOS
            // 
            dgv_LISTAFINALIZADOS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_LISTAFINALIZADOS.Location = new Point(96, 50);
            dgv_LISTAFINALIZADOS.Name = "dgv_LISTAFINALIZADOS";
            dgv_LISTAFINALIZADOS.Size = new Size(698, 386);
            dgv_LISTAFINALIZADOS.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { actualizarToolStripMenuItem, sALIRToolStripMenuItem, vOLVERToolStripMenuItem, fINALIZARDÍAToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(911, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // actualizarToolStripMenuItem
            // 
            actualizarToolStripMenuItem.Name = "actualizarToolStripMenuItem";
            actualizarToolStripMenuItem.Size = new Size(89, 20);
            actualizarToolStripMenuItem.Text = "ACTUALIZAR";
            actualizarToolStripMenuItem.Click += actualizarToolStripMenuItem_Click;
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
            // fINALIZARDÍAToolStripMenuItem
            // 
            fINALIZARDÍAToolStripMenuItem.Name = "fINALIZARDÍAToolStripMenuItem";
            fINALIZARDÍAToolStripMenuItem.Size = new Size(98, 20);
            fINALIZARDÍAToolStripMenuItem.Text = "FINALIZAR DÍA";
            fINALIZARDÍAToolStripMenuItem.Click += fINALIZARDÍAToolStripMenuItem_Click;
            // 
            // VisualizaciónInicidencias_FINALIZADAS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(911, 527);
            Controls.Add(dgv_LISTAFINALIZADOS);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "VisualizaciónInicidencias_FINALIZADAS";
            Text = "VisualizaciónInicidencias_FINALIZADAS";
            ((System.ComponentModel.ISupportInitialize)dgv_LISTAFINALIZADOS).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_LISTAFINALIZADOS;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem actualizarToolStripMenuItem;
        private ToolStripMenuItem sALIRToolStripMenuItem;
        private ToolStripMenuItem vOLVERToolStripMenuItem;
        private ToolStripMenuItem fINALIZARDÍAToolStripMenuItem;
    }
}