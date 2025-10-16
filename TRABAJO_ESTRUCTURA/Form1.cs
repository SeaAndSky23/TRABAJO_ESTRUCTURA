namespace TRABAJO_ESTRUCTURA
{
    public partial class frmINICIO : Form
    {
        public frmINICIO()
        {
            InitializeComponent();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegistroUsuario VentanaRegistroUsuario = new RegistroUsuario();
            VentanaRegistroUsuario.Show();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            InicioDeSesion VentanaInicioSesion = new InicioDeSesion();
            VentanaInicioSesion.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ROLES roles = new ROLES();
            roles.Show();
            this.Hide();
        }
    }
}
