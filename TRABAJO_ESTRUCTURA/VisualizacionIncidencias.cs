using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRABAJO_ESTRUCTURA
{
    public partial class VisualizacionIncidencias : Form
    {
        public VisualizacionIncidencias()
        {
            InitializeComponent();
        }

        private void actualizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgv_ColaReportes.DataSource = null;
            dgv_ColaReportes.DataSource = Program.ColaReportesGLOBAL.Listar();
        }

        private void atenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Tienes los recursos para antender ese problema?", "ATENCIÓN",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                RegistroProblema problemasAtendidos = Program.ColaReportesGLOBAL.Desencolar();
                if (problemasAtendidos != null)
                {
                    MessageBox.Show("Registro correctamente procesado");
                    Program.ListaReportesGlobal.AgregarReporteAtendidos(problemasAtendidos);
                }
                else
                {
                    MessageBox.Show("Ya no hay mas reportes por procesar");
                }
            }
            else
            {
                MessageBox.Show("Porfavor atiende el problema lo más pronto posible");
            }

        }
        private void salToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void vOLVERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ROLES roles = new ROLES();
            roles.Show();
            this.Hide();
        }

        private void dgv_ColaReportes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            VisualizacionIncidencias_en_proceso ver_proceso = new VisualizacionIncidencias_en_proceso();
            ver_proceso.Show();
            this.Hide();
        }
    }
}
