using WinFormsApp1.models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginButten_Click(object sender, EventArgs e)
        {
            List<UserLogin> users = new List<UserLogin>();
            users.Add(new UserLogin() { Password = "1234", UserName = "admin" });
            users.Add(new UserLogin() { Password = "12345", UserName = "admin2" });

            //string str = Console.ReadLine();
            string username = UsernameTexBox.Text;
            string password = PasswordTexBox.Text;

            bool isValidLogin = false;
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].UserName == username && users[i].Password == password)
                {
                    isValidLogin = true;
                    break;
                }
            }

            if (isValidLogin)
            {
                MessageBox.Show("Login successfully    " + username);
                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Login failed");
            }
        }

       






    }
    }

