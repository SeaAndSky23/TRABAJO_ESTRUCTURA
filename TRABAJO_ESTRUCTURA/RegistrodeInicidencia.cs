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
    public partial class RegistrodeInicidencia : Form
    {
        private string usuarioActual;
        public RegistrodeInicidencia(string nombreUsuario)
        {
            InitializeComponent();
            usuarioActual = nombreUsuario;
            lb_Bienvenida.Text = "!hola, " + nombreUsuario;
        }

        private void bt_EnviarReporte_Click(object sender, EventArgs e)
        {
            RegistroProblema registroProblema = new RegistroProblema();
            registroProblema.Usuario = usuarioActual;
            registroProblema.Tipo = cb_TipoIncidencia.Text;
            registroProblema.Descripcion = tb_DescripcionProblema.Text;
            registroProblema.Ubicacion = tb_Ubicacion.Text;
            registroProblema.FechaHora = DateTime.Now;
            MessageBox.Show("Reporte enviado correctamente");
            Program.ColaReportesGLOBAL.Encolar(registroProblema);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmINICIO inicio = new frmINICIO();
            inicio.Show();
            this.Hide();
        }
















        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void RegistrodeInicidencia_Load(object sender, EventArgs e)
        {

        }
    }
}
