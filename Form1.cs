using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpFormEgitim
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

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "HELLO WORLD";
            MessageBox.Show("Merhaba Dünya!!!");

        }

        // ***************************      İLK BÖLÜM SONU      *************************************************


        private void girisbuttonu_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = kullanıcıaditextBox.Text;
            string istenilenKullaniciAdi = "elifka35";
            if (kullaniciAdi == istenilenKullaniciAdi)
            {
                sonuclabel.Text = "Giris basarili. ";
            }
            else
            {
                sonuclabel.Text = "Giris basarisiz, tekrar deneyin .";
            }
        }


        // ***************************      İKİNCİ BÖLÜM SONU      *************************************************


        private void kaydetbutton_Click(object sender, EventArgs e)
        {
            string sonuc = "";

            if (erkekradioButton.Checked)
            {
                sonuc += "Cinsiyet: Erkek \n";
            }
            else if (kadınradioButton.Checked)
            {
                sonuc += "Cinsiyet: Kadın \n";
            }
            else
            {
                sonuc += "Cinsiyet: Diğer \n";
            }

            if (teknolojicheckBox.Checked || müzikcheckBox.Checked || sporcheckBox.Checked)
            {
                sonuc += "\nİlgilendiği Alanlar:\n";

                if (teknolojicheckBox.Checked)
                {
                    sonuc += "- Teknoloji \n";
                }
                if (müzikcheckBox.Checked)
                {
                    sonuc += "- Müzik \n ";
                }
                if (sporcheckBox.Checked)
                {
                    sonuc += " - Spor \n";

                }
            }
            MessageBox.Show(sonuc, " -GENEL BİLGİLENDİRME -");
        }


        // ***************************      ÜÇÜNCÜ BÖLÜM SONU      *************************************************


        private void button2_Click(object sender, EventArgs e)
        {
            int sayi1 = Convert.ToInt32(sayibirmaskedTextBox.Text);
            int sayi2 = Convert.ToInt32(sayiikimaskedTextBox.Text);
            char secilenOperator = Convert.ToChar(operatorlercomboBox.Text);
            int sonuc=0;

            if (secilenOperator == '-')
            {
                sonuc = sayi1 - sayi2;
            }
            else if (secilenOperator == '+')
            {
                sonuc = sayi1 + sayi2;
            }
            else if (secilenOperator == '/')
            {
                sonuc = sayi1 / sayi2;
            }
            else if (secilenOperator == '*')
            {
                sonuc = sayi1 * sayi2;
            }
            else
            {
               MessageBox.Show("Lutfen gecerli bir operator giriniz.");
            }
            sonuclistBox.Items.Add(sonuc.ToString());
        }
    }
}


// ***************************      DÖRDÜNCÜ BÖLÜM SONU      *************************************************