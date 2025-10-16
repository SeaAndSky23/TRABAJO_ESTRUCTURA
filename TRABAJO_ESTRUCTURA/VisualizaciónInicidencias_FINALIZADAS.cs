using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TRABAJO_ESTRUCTURA
{
    public partial class VisualizaciónInicidencias_FINALIZADAS : Form
    {
        public VisualizaciónInicidencias_FINALIZADAS()
        {
            InitializeComponent();
        }

        private void actualizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgv_LISTAFINALIZADOS.DataSource = null;
            dgv_LISTAFINALIZADOS.DataSource = Program.PilaReportesGlobal.Listar();
        }

        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void vOLVERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VisualizacionIncidencias_en_proceso en_proceso = new VisualizacionIncidencias_en_proceso();
            en_proceso.Show();
            this.Hide();
        }

        private void fINALIZARDÍAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Program.PilaReportesGlobal.VerificarVacio()) 
            {
                MessageBox.Show("No hay reportes finalizados.");
            }
            else
            {
                //CREAR ARCHIVO
                TextWriter FINALIZADOS = new StreamWriter("C:\\Users\\ESTUDIANTE\\Desktop\\ReportesFinalizados.txt" + DateTime.Now.ToString("yyyy-MM-dd"),true);
                FINALIZADOS.WriteLine("********************REPORTES FINALIZADOS*******************");
                FINALIZADOS.WriteLine("Fecha: " + DateTime.Now);
                //
                List<RegistroProblema> lista_finalizados = Program.PilaReportesGlobal.Listar();
                foreach (RegistroProblema i in lista_finalizados)
                {
                    FINALIZADOS.WriteLine("Usuario: " + i.Usuario);
                    FINALIZADOS.WriteLine("Tipo de problema: " + i.Tipo);
                    FINALIZADOS.WriteLine("Descripción del problema: " + i.Descripcion);
                    FINALIZADOS.WriteLine("Ubicación del problema: " + i.Ubicacion);
                    FINALIZADOS.WriteLine("Enviado: " + i.FechaHora);
                }
                FINALIZADOS.WriteLine("Número total de reportes finalizados con exito: " + lista_finalizados.Count);
                FINALIZADOS.Close();

            }
        }
    }
}
