Kumo Akira
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Simple_claculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double a = 0, b = 0;
        private void GetInputs() //Get and filter input
        {
            try
            {
                a = double.Parse(textBox1.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid Value 1", "Error", MessageBoxButtons.OK);
            }
            try
            {
                b = double.Parse(textBox2.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid Value 2", "Error", MessageBoxButtons.OK);
            }
        }
        private void Switch()
        {

        }
        
        private void Form1_Load(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e)
        { }

        private void textBox1_TextChanged_1(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e)
        {

            GetInputs();
            double c = a + b;
            textBox3.Text = c.ToString();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            GetInputs();
            double c = a * b;
            textBox3.Text = c.ToString();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GetInputs();
            double c = a - b;
            textBox3.Text = c.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            GetInputs();
            double c = a / b;
            textBox3.Text = c.ToString();
        }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < '0' || e.KeyChar > '9')
            { e.Handled = false; }
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < '0' || e.KeyChar > '9')
            { e.Handled = false; }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click_1(object sender, EventArgs e)
        {

        }
    }
}
