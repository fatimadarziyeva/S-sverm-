namespace Səsvermə
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<string> adlar = new List<string>();
        List<int> sesler = new List<int>();
        List<ProgressBar> qrafikler = new List<ProgressBar>();
        List<Label> sayLabeller = new List<Label>();
        List<Label> faizLabeller = new List<Label>();

        int umumiSes = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        void QrafikiYenile()
        {
            if (umumiSes == 0) return;

            for (int i = 0; i < adlar.Count; i++)
            {
                int faiz = (sesler[i] * 100) / umumiSes;
                qrafikler[i].Value = faiz;
                sayLabeller[i].Text = sesler[i].ToString();
                faizLabeller[i].Text = faiz + "%";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Zəhmət olmasa namizədin adını yazın!");
                return;
            }

            int sira = adlar.Count; 
            string ad = textBox1.Text.Trim();

            adlar.Add(ad);
            sesler.Add(0);

            Panel setir = new Panel();
            setir.Size = new Size(900, 65);
            setir.BackColor = Color.Navy;

            Label lblAd = new Label();
            lblAd.AutoSize = false;
            lblAd.MaximumSize = new Size(260, 0);
            lblAd.Text = ad;
            lblAd.ForeColor = Color.White;
            lblAd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAd.Location = new Point(10, 0);
            lblAd.Size = new Size(260, 65); 
            lblAd.TextAlign = ContentAlignment.MiddleLeft; 

            Button btnSes = new Button();
            btnSes.Text = "Səs ver";
            btnSes.BackColor = Color.RoyalBlue;
            btnSes.ForeColor = Color.White;
            btnSes.Location = new Point(280, 17);
            btnSes.Size = new Size(95, 30);

            btnSes.Click += (s, ev) =>
            {
                sesler[sira]++;
                umumiSes++;
                label15.Text = umumiSes.ToString();
                QrafikiYenile();
            };

            ProgressBar pb = new ProgressBar();
            pb.Location = new Point(390, 20);
            pb.Size = new Size(370, 25);
            pb.Maximum = 100;

            Label lblSay = new Label();
            lblSay.Text = "0";
            lblSay.ForeColor = Color.White;
            lblSay.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSay.Location = new Point(775, 20);
            lblSay.Size = new Size(40, 25);

            Label lblFaiz = new Label();
            lblFaiz.Text = "0%";
            lblFaiz.ForeColor = Color.White;
            lblFaiz.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFaiz.Location = new Point(820, 20);
            lblFaiz.Size = new Size(55, 25);

            qrafikler.Add(pb);
            sayLabeller.Add(lblSay);
            faizLabeller.Add(lblFaiz);

            setir.Controls.Add(lblAd);
            setir.Controls.Add(btnSes);
            setir.Controls.Add(pb);
            setir.Controls.Add(lblSay);
            setir.Controls.Add(lblFaiz);

            flowLayoutPanel1.Controls.Add(setir);
            textBox1.Clear();
            textBox1.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (adlar.Count == 0 || umumiSes == 0)
            {
                MessageBox.Show("Hələ səs verilməyib!");
                return;
            }

            int maxSes = sesler[0];
            string qalibAd = adlar[0];
            int beraberSay = 1;

            for (int i = 1; i < sesler.Count; i++)
            {
                if (sesler[i] > maxSes)
                {
                    maxSes = sesler[i];
                    qalibAd = adlar[i];
                    beraberSay = 1;
                }
                else if (sesler[i] == maxSes)
                {
                    beraberSay++;
                }
            }

            if (beraberSay > 1)
                label17.Text = "Səslər bərabərdir (" + maxSes + " səs)";
            else
                label17.Text = qalibAd + " (" + maxSes + " səs)";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            adlar.Clear();
            sesler.Clear();
            qrafikler.Clear();
            sayLabeller.Clear();
            faizLabeller.Clear();
            flowLayoutPanel1.Controls.Clear();

            umumiSes = 0;
            label15.Text = "0";
            label17.Text = "---";
            textBox1.Clear();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
    }
}