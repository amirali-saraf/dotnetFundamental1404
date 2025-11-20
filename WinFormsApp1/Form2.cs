using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.models;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void submitbutten_Click(object sender, EventArgs e)
        {
            List<UserInformation> usersinformation = new List<UserInformation>();
            usersinformation.Add(new UserInformation()
            {
                firstname = textBoxfirst.Text,
                lastname = textBoxlast.Text,
                birthday = textBoxbirthday.Text,
                email = textBoxemail.Text
            });



            if (string.IsNullOrWhiteSpace(textBoxfirst.Text) ||
    string.IsNullOrWhiteSpace(textBoxlast.Text) ||
    string.IsNullOrWhiteSpace(textBoxemail.Text) ||
    string.IsNullOrWhiteSpace(textBoxbirthday.Text))
            {
                MessageBox.Show("Please complete all text boxes");
            }
            else
            {
                MessageBox.Show("Successfully");
                this.Hide();
            }








        }
    }
}
