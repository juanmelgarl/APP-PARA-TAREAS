using Microsoft.Extensions.Configuration;

namespace WinFormsApp2
{
    public partial class Userform : Form
    {
        private readonly string UsernameCorrect = "juanmelgar321";
        private readonly string Password = "apple123";

        public IConfigurationRoot Configuration { get; }

     
        public Userform()
        {
            InitializeComponent();
        }

        public Userform(IConfigurationRoot configuration)
        {
            InitializeComponent();   
            Configuration = configuration;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        public bool Isvalid()
        {
            if (txtuser.Text != UsernameCorrect)
            {
                MessageBox.Show("El usuario es incorrecto");
                return false;
            }

            if (txtpassword.Text != Password)
            {
                MessageBox.Show("La contraseña es incorrecta");
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Isvalid())
            {
                MessageBox.Show("Bienvenido...");
                
                new Form2().Show();
                this.Hide();
            }
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
