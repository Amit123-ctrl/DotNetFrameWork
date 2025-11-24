using ClassLibrary1; // or whatever your assembly namespace is
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int a = int.Parse(txtA.Text);
                int b = int.Parse(txtB.Text);

                int result = Class1.sum(a, b);

                lblResult.Text = "Result: " + result.ToString();
            }
            catch
            {
                lblResult.Text = "Invalid input. Enter numbers.";
            }
        }

        private void txtA_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
