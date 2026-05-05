using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace first_project_CALC
{
    public partial class Form1 : Form
    {
        // This is where you will put you variable
        int num1;
        int num2;
        int total = 0;


        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            num1 = int.Parse(txtNum1.Text);
            num2 = int.Parse(txtNum2.Text);

            total = num1 + num2;

            lblTotal.Text = "Your sum:" + total;

        }
    }
}
