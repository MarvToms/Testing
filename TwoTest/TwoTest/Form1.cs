using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TwoTest
{
    public partial class registerForm : Form
    {
        public string registerUsername { get; private set; }
        public string registerPassword { get; private set; }


        public registerForm()
        {
            InitializeComponent();
        }

        private void registerForm_Load(object sender, EventArgs e)
        {

        }

        private void regBtn1_Click(object sender, EventArgs e)
        {
            registerUsername = regUser.Text;
            registerPassword = regPass.Text;

            if (string.IsNullOrWhiteSpace(registerUsername) || string.IsNullOrWhiteSpace(registerPassword))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }


            if (!Regex.IsMatch(registerPassword, @"[!@#$%^&*()_\-+=\[\]{};:'"",.<>?/\\|`~]"))
            {
                MessageBox.Show("Password must contain at least one special character.");
                return;
            }


            if (!Regex.IsMatch(registerPassword, @"[0-9]"))
            {
                MessageBox.Show("Password must contain at least one number.");
                return;
            }


            if (!Regex.IsMatch(registerPassword, @"[A-Z]"))
            {
                MessageBox.Show("Password must contain at least one capital letter.");
                return;
            }

            MessageBox.Show("Registration Successful!");

            DialogResult = DialogResult.OK;
            this.Close();


        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            regUser.Clear();
            regPass.Clear();
        }
    }
}
