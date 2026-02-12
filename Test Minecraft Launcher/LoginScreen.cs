using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_Minecraft_Launcher
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }

        public static string username;

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {
            if(Properties.Settings.Default.RememberMeAct == true)
            {
                TxtUsername.Text = Properties.Settings.Default.username;
                RememberMe.Checked = true;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {

            if(string.IsNullOrEmpty(TxtUsername.Text))
                {
                MessageBox.Show("Please enter a username.", "HyMineLauncher");
            }

            else
            {

                if (RememberMe.Checked)
                {
                    Properties.Settings.Default.RememberMeAct = true;
                    Properties.Settings.Default.username = TxtUsername.Text;
                }

                else
                {
                    Properties.Settings.Default.RememberMeAct = false;
                    Properties.Settings.Default.username = "none";
                }
                Properties.Settings.Default.Save();
                username = TxtUsername.Text;
                MainScreen x = new MainScreen();
                x.Show();
                Hide();

            }
          
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
