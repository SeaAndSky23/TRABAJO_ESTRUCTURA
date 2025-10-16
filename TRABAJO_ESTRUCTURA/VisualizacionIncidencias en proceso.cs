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
    public partial class VisualizacionIncidencias_en_proceso : Form
    {
        public VisualizacionIncidencias_en_proceso()
        {
            InitializeComponent();
        }

        private void aCTUALIZARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgv_ListaAtendiendose.DataSource = null;
            dgv_ListaAtendiendose.DataSource = Program.ListaReportesGlobal.Listar();
        }

        private void vOLVERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VisualizacionIncidencias ver_incidencias = new VisualizacionIncidencias();
            ver_incidencias.Show();
            this.Hide();
        }

        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fINALIZARCASOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgv_ListaAtendiendose.CurrentRow == null)
            {
                MessageBox.Show("Porfavor selecciona una reporte");
            }
            RegistroProblema seleccionado = (RegistroProblema)dgv_ListaAtendiendose.CurrentRow.DataBoundItem;
            if (MessageBox.Show("¿Estas seguro de dar por finalizado el reporte?", "ATENCIÓN",
       MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.ListaReportesGlobal.EliminarReporteFINALIZADO(seleccionado);
                Program.PilaReportesGlobal.Apilar(seleccionado);
            }
            else
            {
                MessageBox.Show("Porfavor asegurate de su conclusión");
            }
        }
    }
}
