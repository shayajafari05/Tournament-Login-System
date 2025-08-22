using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LATournamentLoginSystem
{
    public partial class Form1 : Form
    {
        string Username, Password;
        int attempt = 0;
        Form Form2 = new Form2();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult iExit;
            iExit = MessageBox.Show("Confirm if you want to exit", "Tournament Login System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iExit == DialogResult.Yes)
            {
                Application.Exit(); 
                
                //if user selects yes they can exit the application
            }

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Username = txtUsername.Text;
            Password = txtPassword.Text;

            if (Username == "admin" && Password == "12345")
            {
                MessageBox.Show("Welcome to Tournament Login System", "Login System");
                Form2.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("You have entered invalid details", "Login System");
                btnReset_Click(sender, e);
                attempt++;
                txtPassword.Clear();
                txtUsername.Clear();
                txtUsername.Focus();


            }

            if (attempt == 3)
            {
                MessageBox.Show("You have entered invalid details, see system admin to change password", "Login System");
                Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnKey_Click(object sender, EventArgs e)
        {
            Form Form3 = new Form3();

            Form3.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult iReset;
            iReset = MessageBox.Show("Confirm if you want to reset", "Tournament Login System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (iReset == DialogResult.Yes)
            {
               txtPassword.Clear();
               txtUsername.Clear();

                //if user selects yes the text boxes will be clear and ready for data entry
            }
        }
    }
}
