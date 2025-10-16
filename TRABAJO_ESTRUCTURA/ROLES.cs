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
    public partial class ROLES : Form
    {
        public ROLES()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InicioSesionAutoridad ventanainiciosesionautoridad = new InicioSesionAutoridad();
            ventanainiciosesionautoridad.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmINICIO ventanaRegistroCiudadano = new frmINICIO();
            ventanaRegistroCiudadano.Show();
            this.Hide();
        }
    }
}
