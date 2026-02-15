using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_toy_company4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String user = "Admin";
            String pass = "123";

            if (textBox1.Text == user && textBox2.Text == pass)

            {
                DialogResult m1;
                m1 = MessageBox.Show("Login Successfull!!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (m1.ToString() == "OK")
                {
                    this.Hide();
                    Home home = new Home();
                    home.Show();

                }
            }
            else if (textBox2.Text == pass)
            {
                DialogResult m2;
                m2 = MessageBox.Show("Invalid Username", "Invalid", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m2.ToString() == "Retry")
                {
                    textBox1.Clear();
                    textBox1.Focus();
                }
            }
            else if (textBox1.Text == user)
            {
                DialogResult m3;
                m3 = MessageBox.Show("Invalid Password", "Invalid", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m3.ToString() == "Retry")
                {
                    textBox2.Clear();
                    textBox2.Focus();
                }
            }
            else
            {
                DialogResult m4;
                m4 = MessageBox.Show("Invalid Username & Password", "Invalids", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m4.ToString() == "Retry")
                {
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
    
}
