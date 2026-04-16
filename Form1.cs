using System;
using System.Data;
using System.Windows.Forms;

namespace CALCULATOR
{
    public partial class Form1 : Form
    {
        private string currentcalculation = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Handles number and operator buttons
        private void button_click(object sender, EventArgs e)
        {
            currentcalculation += (sender as Button).Text;
            txtOutput.Text = currentcalculation;
        }
        private void button_sum_click(object sender, EventArgs e)
        {
            currentcalculation += (sender as Button).Text;
            txtOutput.Text = currentcalculation;
        }

        // Handles "=" button
        private void button_equal_click(object sender, EventArgs e)
        {
            string formattedCalculation = currentcalculation;

            try
            {
                txtOutput.Text = new DataTable().Compute(formattedCalculation, null).ToString();
                currentcalculation = txtOutput.Text;
            }
            catch (Exception)
            {
                txtOutput.Text = "ERROR";
                currentcalculation = "";
            }
        }

        // Clear all
        private void button_clear_click(object sender, EventArgs e)
        {
            txtOutput.Text = "0";
            currentcalculation = "";
        }

        // Backspace (clear one character)
        private void button_clearEntry_click(object sender, EventArgs e)
        {
            if (currentcalculation.Length > 0)
            {
                currentcalculation = currentcalculation.Remove(currentcalculation.Length - 1, 1);
            }

            txtOutput.Text = currentcalculation;
        }
    }
}