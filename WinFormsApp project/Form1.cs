using System.Drawing.Text;

namespace WinFormsApp_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                int a, b;
                a = Convert.ToInt32(textBox1.Text);
                b = Convert.ToInt32(textBox2.Text);

                if (a > 0)
                {
                    label3.Text = "positive";
                }
                else
                {
                    label3.Text = "negative";
                }

                if (b > 0)
                {
                    label4.Text = "positive";
                }
                else
                {
                    label4.Text = "negative";
                }



            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                int a, b, c;

                a = Convert.ToInt32(textBox1.Text);
                b = Convert.ToInt32(textBox2.Text);
               
                c = a + b;

                textBox3.Text = c.ToString();


            }

            
                


            


        }
    }
}