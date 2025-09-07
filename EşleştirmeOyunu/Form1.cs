using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EşleştirmeOyunu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rasgele = new Random();
        int süre = 5;
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            skor = 0;

            timer1.Start();
            btnBaslat.Enabled = false;

            int sayi1, sayi2, sayi3, sayi4, sayi5,sayi6,sayi7,
                sayi8,sayi9,sayi10,sayi11,sayi12;

            sayi1 = rasgele.Next(0,50);
            sayi2 = rasgele.Next(0,50);
            sayi3 = rasgele.Next(0,50);
            sayi4 = rasgele.Next(0,50);
            sayi5 = rasgele.Next(0,50);
            sayi6 = rasgele.Next(0,50);
            sayi7 = rasgele.Next(0,50);
            sayi8 = rasgele.Next(0,50);
            sayi9 = rasgele.Next(0,50);
            sayi10 = rasgele.Next(0,50);
            sayi11 = rasgele.Next(0,50);
            sayi12 = rasgele.Next(0,50);

            

            

            label1.Text=sayi1.ToString();
            label2.Text=sayi2.ToString();
            label3.Text=sayi3.ToString();
            label4.Text=sayi4.ToString();
            label5.Text=sayi5.ToString();
            label6.Text=sayi6.ToString();
            label7.Text=sayi7.ToString();
            label8.Text=sayi8.ToString();
            label9.Text=sayi9.ToString();
            label10.Text=sayi10.ToString();
            label11.Text=sayi11.ToString();
            label12.Text=sayi12.ToString();

        }
        int skor = 0;
        private  int TextBox;
        private void btnKontrol_Click(object sender, EventArgs e)
        {
            List<Label> labels = new List<Label> { label1, label2, label3,
            label4, label5, label6, label7, label8, label9, label10, label11, label12};
            List<System.Windows.Forms.TextBox> textBoxes = new List<System.Windows.Forms.TextBox>
            {
                   textBox1, textBox2, textBox3,
                   textBox4, textBox5, textBox6,
                   textBox7, textBox8, textBox9,
                   textBox10, textBox11, textBox12
            };


            int skor = 0;
            for (int i = 0; i < labels.Count; i++)
            {
                if (labels[i].Text == textBoxes[i].Text)
                {
                    textBoxes[i].BackColor = Color.Green;
                    skor++;
                }
                else
                {
                    textBoxes[i].BackColor = Color.Red;
                }
            }
            if (skor == labels.Count)
            {
                MessageBox.Show("TEBRİKLER OYUNU KAZANDINIZ");
            }
            else
            {
                MessageBox.Show("ÜZGÜNÜM KAYBETTİN Ceviz ye :)");
            }




           

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            süre--;
            label13.Text=süre.ToString();
            if (süre == 0) 
            {
                timer1.Stop();
                groupBox1.Visible = false;
                süre = 10;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
         

        }

        private void BtnTekrar_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            timer1.Start();
            BtnTekrar.Enabled=true;
        }
    }
}
