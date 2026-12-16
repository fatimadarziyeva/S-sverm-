namespace Səsvermə
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int ses1 = 0;
        int ses2 = 0;
        int ses3 = 0;
        int umumiSes = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }

        void QrafikiYenile()
        {
            int faiz1 = (ses1 * 100) / umumiSes;
            int faiz2 = (ses2 * 100) / umumiSes;
            int faiz3 = (ses3 * 100) / umumiSes;

            progressBar1.Value = faiz1;
            progressBar2.Value = faiz2;
            progressBar3.Value = faiz3;

            label11.Text = faiz1 + "%";
            label12.Text = faiz2 + "%";
            label13.Text = faiz3 + "%";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Zəhmət olmasa bütün namizədlərin adlarını daxil edin!");
            }
            else
            {
                label5.Text = textBox1.Text;
                label6.Text = textBox2.Text;
                label7.Text = textBox3.Text;

                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;

                groupBox1.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ses1++;
            umumiSes++;
            label8.Text = ses1.ToString();
            label15.Text = umumiSes.ToString();
            QrafikiYenile();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ses2++;
            umumiSes++;
            label9.Text = ses2.ToString();
            label15.Text = umumiSes.ToString();
            QrafikiYenile();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ses3++;
            umumiSes++;
            label10.Text = ses3.ToString();
            label15.Text = umumiSes.ToString();
            QrafikiYenile();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (umumiSes == 0)
            {
                MessageBox.Show("Hələ heç kim səs verməyib!");
            }
            else if (ses1 > ses2 && ses1 > ses3)
            {
                label17.Text = label5.Text + " (" + ses1 + " səs)";
            }
            else if (ses2 > ses1 && ses2 > ses3)
            {
                label17.Text = label6.Text + " (" + ses2 + " səs)";
            }
            else if (ses3 > ses1 && ses3 > ses2)
            {
                label17.Text = label7.Text + " (" + ses3 + " səs)";
            }
            else
            {
                label17.Text = "Səslər bərabərdir!";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ses1 = 0;
            ses2 = 0;
            ses3 = 0;
            umumiSes = 0;

            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            label5.Text = "Namizəd 1";
            label6.Text = "Namizəd 2";
            label7.Text = "Namizəd 3";

            label8.Text = "0";
            label9.Text = "0";
            label10.Text = "0";

            label11.Text = "0%";
            label12.Text = "0%";
            label13.Text = "0%";

            label15.Text = "0";
            label17.Text = "---";

            progressBar1.Value = 0;
            progressBar2.Value = 0;
            progressBar3.Value = 0;

            groupBox1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }
    }
}