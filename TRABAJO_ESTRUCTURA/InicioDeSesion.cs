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
    public partial class InicioDeSesion : Form
    {
        public InicioDeSesion()
        {
            InitializeComponent();
        }

        private void btIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                TextReader InicioSesion = new StreamReader(@"C:\Users\ESTUDIANTE\Desktop\TRABAJO_ESTRUCTURA\TRABAJO_ESTRUCTURA\bin\Debug\" + tbNombre.Text + ".txt");
                InicioSesion.ReadLine();

                string LineaDNI = InicioSesion.ReadLine();
                InicioSesion.Close();

                if (LineaDNI != null && LineaDNI.Contains(TbDNI.Text))
                {
                    string nombreUsuario = tbNombre.Text;
                    MessageBox.Show("Se inicio Sesion");

                    //ABRIMOS EL REGISTRO DE INICIDENCIA:
                    RegistrodeInicidencia VentanaRegistrodeIncidencia = new RegistrodeInicidencia(nombreUsuario);
                    VentanaRegistrodeIncidencia.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("No se pudo iniciar Sesion");
                }
            }
            catch (Exception z)
            {
                MessageBox.Show("Hubo un error" + z, "Error");
            }
        }

        private void TbDNI_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
