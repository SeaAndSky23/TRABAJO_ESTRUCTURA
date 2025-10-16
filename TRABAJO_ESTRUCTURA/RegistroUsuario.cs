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
    public partial class RegistroUsuario : Form
    {
        private string codigo_telefono;
        private bool codigo_generado = false;
        public RegistroUsuario()
        {
            InitializeComponent();
            lblVerificacion.Visible = false;
            tbVerificacion.Visible = false;
        }

        private void btRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!codigo_generado)
                {
                    Random rnd = new Random();
                    codigo_telefono = rnd.Next(1000, 999999).ToString();
                    MessageBox.Show("Tu código de verificación es: " + codigo_telefono + " porfavor ingresalo");

                    lblVerificacion.Visible = true;
                    tbVerificacion.Visible = true;

                    btRegistrar.Text = "Verificar teléfono y registrar";
                    codigo_generado = true;
                }
                else
                {
                    if (tbVerificacion.Text == codigo_telefono)
                    {
                        TextWriter RegistrarUsuario = new StreamWriter(@"C:\Users\ESTUDIANTE\Desktop\TRABAJO_ESTRUCTURA\TRABAJO_ESTRUCTURA\bin\Debug\" + tbNombre.Text + ".txt", true);
                        RegistrarUsuario.WriteLine("Nombres Completos: " + tbNombre.Text);
                        RegistrarUsuario.WriteLine("Documento de Identidad: " + TbDNI.Text);
                        RegistrarUsuario.WriteLine("Teléfono: " + tbTelefono.Text);
                        RegistrarUsuario.Close();
                        MessageBox.Show("Usuario registrado correctamente");
                        tbNombre.Clear();
                        TbDNI.Clear();
                        tbTelefono.Clear();
                        tbVerificacion.Clear();
                        btRegistrar.Text = "Registrar";
                        lblVerificacion.Visible = false;
                        tbVerificacion.Visible = false;
                        codigo_generado = false;
                    }
                    else
                    {
                        MessageBox.Show("El código de verificación no es correcto");
                    }
                }
            }
            catch (Exception x)
            {
                MessageBox.Show("Hubo un error" + x, "Error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmINICIO inicio = new frmINICIO();
            inicio.Show();
            this.Hide();
        }
    }
}
