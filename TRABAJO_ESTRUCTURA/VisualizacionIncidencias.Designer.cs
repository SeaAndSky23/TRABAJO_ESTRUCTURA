
namespace TRABAJO_ESTRUCTURA
{
    partial class VisualizacionIncidencias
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
            dgv_ColaReportes = new DataGridView();
            menuStrip1 = new MenuStrip();
            actualizarToolStripMenuItem = new ToolStripMenuItem();
            atenderToolStripMenuItem = new ToolStripMenuItem();
            salToolStripMenuItem = new ToolStripMenuItem();
            vOLVERToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_ColaReportes).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_ColaReportes
            // 
            dgv_ColaReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_ColaReportes.Location = new Point(27, 86);
            dgv_ColaReportes.Name = "dgv_ColaReportes";
            dgv_ColaReportes.Size = new Size(795, 252);
            dgv_ColaReportes.TabIndex = 0;
            dgv_ColaReportes.CellContentClick += dgv_ColaReportes_CellContentClick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { actualizarToolStripMenuItem, atenderToolStripMenuItem, salToolStripMenuItem, vOLVERToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(937, 24);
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
            // atenderToolStripMenuItem
            // 
            atenderToolStripMenuItem.Name = "atenderToolStripMenuItem";
            atenderToolStripMenuItem.Size = new Size(69, 20);
            atenderToolStripMenuItem.Text = "ATENDER";
            atenderToolStripMenuItem.Click += atenderToolStripMenuItem_Click;
            // 
            // salToolStripMenuItem
            // 
            salToolStripMenuItem.Name = "salToolStripMenuItem";
            salToolStripMenuItem.Size = new Size(49, 20);
            salToolStripMenuItem.Text = "SALIR";
            salToolStripMenuItem.Click += salToolStripMenuItem_Click;
            // 
            // vOLVERToolStripMenuItem
            // 
            vOLVERToolStripMenuItem.Name = "vOLVERToolStripMenuItem";
            vOLVERToolStripMenuItem.Size = new Size(60, 20);
            vOLVERToolStripMenuItem.Text = "VOLVER";
            vOLVERToolStripMenuItem.Click += vOLVERToolStripMenuItem_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(670, 466);
            button1.Name = "button1";
            button1.Size = new Size(235, 35);
            button1.TabIndex = 2;
            button1.Text = "Visualizar reportes en proceso";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // VisualizacionIncidencias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 544);
            Controls.Add(button1);
            Controls.Add(dgv_ColaReportes);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "VisualizacionIncidencias";
            Text = "VisualizacionIncidencias";
            ((System.ComponentModel.ISupportInitialize)dgv_ColaReportes).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private DataGridView dgv_ColaReportes;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem actualizarToolStripMenuItem;
        private ToolStripMenuItem atenderToolStripMenuItem;
        private ToolStripMenuItem salToolStripMenuItem;
        private ToolStripMenuItem vOLVERToolStripMenuItem;
        private Button button1;
    }
}