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
    public partial class InicioSesionAutoridad : Form
    {
        public InicioSesionAutoridad()
        {
            InitializeComponent();
        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        private void btIngresar_autoridad_Click(object sender, EventArgs e)
        {
            if (tbCodigo_autoridad.Text == "MUNICIPALIDAD")
            {
                MessageBox.Show("INGRESASTE CORRECTAMENTE AL SISTEMA");
                VisualizacionIncidencias verReportes = new VisualizacionIncidencias();
                verReportes.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("CÓDIGO INCORRECTO, PORFAVOR DIGITALO CORRECTAMENTE");
                tbCodigo_autoridad.Clear();
            }
        }
    }
}
