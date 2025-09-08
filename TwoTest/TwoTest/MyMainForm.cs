namespace TwoTest
{
    public partial class MainFomr : Form
    {
         string user="";
         string pass = "";

        public MainFomr()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            

            string enterUser = txtBox1.Text;
            string enterPass = txtBox2.Text;

            if (string.IsNullOrEmpty(user) ||string.IsNullOrEmpty(pass))
            {
                /* MessageBox.Show("Login Successful!");
                 lblOne.Text = "Welcome, " + enterUser + "!";*/
                MessageBox.Show("Login Failed.");
                lblOne.Text = "Register an account to login";
               

            }
            else if (enterUser == user && enterPass == pass)
            {
                
                MessageBox.Show("Login Successful!");
                lblOne.Text = "Welcome, " + enterUser + "!";
            }
            else
            {
                /*MessageBox.Show("Login Failed.");
                lblOne.Text = "Register an account to login";*/

                MessageBox.Show("Wrong username and password");

            }


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            txtBox1.Clear();
            txtBox2.Clear();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           this.Hide();

            using (registerForm regForm = new registerForm())
            {
                if (regForm.ShowDialog() == DialogResult.OK)
                {
                    user = regForm.registerUsername;
                    pass = regForm.registerPassword;
                    MessageBox.Show("You could now login");
                }
            }

            txtBox1.Clear();
            txtBox2.Clear();
            lblOne.Text = "";

            this.Show();
        }
        
    }
}
