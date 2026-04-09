using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace calculator_pink
{
    public partial class Form1 : Form
    {
        //the global variable
        private string currentCalculation = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        //the function of all buttons click
        private void button_click(object sender , EventArgs e)
        {
            currentCalculation += (sender as Button).Text;
            txtoutput.Text = currentCalculation;
        }

        //the equal button
        private void Button_Equals_click(object sender, EventArgs e)
        {
            string formatedcalculation = currentCalculation;
            try
            {
                txtoutput.Text = new DataTable().Compute(formatedcalculation, null).ToString();
                currentCalculation = txtoutput.Text;
            }
            catch (Exception)
            {
                txtoutput.Text = "ERROR";
                currentCalculation = "";
            }
        }

        //the clear button
        private void button_clear_click(object sender, EventArgs e)
        {
            txtoutput.Text = "0";
            currentCalculation = "";
        }

        //the clear step by step button
        private void button_clearEntry_click(object sender , EventArgs e)
        {
            if(currentCalculation.Length > 0)
            {
                currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1, 1);
            }
            txtoutput.Text = currentCalculation;
        }
    }
}
