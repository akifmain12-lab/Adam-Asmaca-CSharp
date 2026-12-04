using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        
        string[] kelimeler = {
            "BİLGİSAYAR", "ALGORİTMA", "PROGRAMLAMA", "YAZILIM", "DONANIM",
            "KLAVYE", "İŞLEMCİ", "EKRAN", "İNTERNET", "VERİTABANI",
            "DEĞİŞKEN", "DÖNGÜ", "NESNE", "SINIF", "DERLEYİCİ",
            "İSTANBUL", "ANKARA", "İZMİR", "ANTALYA", "BURSA",
            "TRABZON", "ESKİŞEHİR", "ÇANAKKALE", "GAZİANTEP", "KONYA",
            "SAMSUN", "ERZURUM", "MUĞLA", "MARDİN", "KAPADOKYA",
            "KAPLAN", "PENGUEN", "ZÜRAFA", "KELEBEK", "KAPLUMBAĞA",
            "KARINCA", "YUNUS", "KARTAL", "BUKALEMUN", "FİLAMİNGO",
            "KÖPEKBALIĞI", "TİMSAH", "KANGURU", "PAPAĞAN", "SİNCAP",
            "KÜTÜPHANE", "TELEVİZYON", "BUZDOLABI", "GÖZLÜK", "ŞEMSİYE",
            "BİLEKLİK", "PUSULA", "TELESKOP", "MİKROSKOP", "ANSİKLOPEDİ",
            "CUMHURİYET", "GEZEGEN", "ASTRONOT", "OKYANUS", "YANARDAĞ"
        };

        string secilenkelime = "";
        char[] ekrandakitireler;
        int kalanhak = 6;
        Random rastgele = new Random();

        public Form2()
        {
            InitializeComponent();
        }

        
        private void Form2_Load(object sender, EventArgs e)
        {
            pictureBox1.Paint += pictureBox1_Paint;
            OyunuBaslat();
        }

        
        private void OyunuBaslat()
        {
            kalanhak = 6;
            label3.Text = "Kalan Hak: " + kalanhak.ToString();
            button1.Enabled = true;

           
            comboBox1.Items.Clear();
            string alfabe = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";
            foreach (char harf in alfabe)
            {
                comboBox1.Items.Add(harf.ToString());
            }

            
            secilenkelime = kelimeler[rastgele.Next(kelimeler.Length)];
            ekrandakitireler = new char[secilenkelime.Length];
            for (int i = 0; i < ekrandakitireler.Length; i++)
            {
                ekrandakitireler[i] = '_';
            }
            label2.Text = string.Join(" ", ekrandakitireler);

           
            pictureBox1.Invalidate();
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce listeden bir harf seçin!", "Uyarı");
                return;
            }

          
            char secilenHarf = comboBox1.SelectedItem.ToString()[0];
            comboBox1.Items.Remove(comboBox1.SelectedItem);

            bool dogruMu = false;

            for (int i = 0; i < secilenkelime.Length; i++)
            {
                if (secilenkelime[i] == secilenHarf)
                {
                    ekrandakitireler[i] = secilenHarf;
                    dogruMu = true;
                }
            }

            if (dogruMu)
            {
                label2.Text = string.Join(" ", ekrandakitireler);

                if (!label2.Text.Contains("_"))
                {
                    MessageBox.Show("Tebrikler, kelimeyi buldun! Doğru kelime: " + secilenkelime, "Kazandın");
                    button1.Enabled = false;
                }
            }
            else
            {
                kalanhak--;
                label3.Text = "Kalan Hak: " + kalanhak.ToString();
                pictureBox1.Invalidate(); 

                if (kalanhak == 0)
                {
                    MessageBox.Show("Hakkın bitti! Doğru kelime: " + secilenkelime, "Kaybettin");
                    button1.Enabled = false;
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen kalem = new Pen(Color.Black, 4);

            g.DrawLine(kalem, 20, 230, 120, 230); 
            g.DrawLine(kalem, 70, 230, 70, 20);   
            g.DrawLine(kalem, 70, 20, 150, 20);   
            g.DrawLine(kalem, 150, 20, 150, 50);  

            
            int hata = 6 - kalanhak;

            if (hata >= 1) g.DrawEllipse(kalem, 130, 50, 40, 40);   
            if (hata >= 2) g.DrawLine(kalem, 150, 90, 150, 160);
            if (hata >= 3) g.DrawLine(kalem, 150, 105, 120, 135); 
            if (hata >= 4) g.DrawLine(kalem, 150, 105, 180, 135); 
            if (hata >= 5) g.DrawLine(kalem, 150, 160, 125, 200); 
            if (hata >= 6) g.DrawLine(kalem, 150, 160, 175, 200); 
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
