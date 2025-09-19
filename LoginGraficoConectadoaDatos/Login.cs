using CapaNegocios;
namespace LoginGraficoConectadoaDatos
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            string usuario = textusuario.Text;
            string clave = textclave.Text;
            if (CN_Login.ValidarLogin(usuario, clave))

            {
                MessageBox.Show("Bienvenido","Login realizado" , MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            { 
              MessageBox.Show("login Fallido", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }
    }
}
