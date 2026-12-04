using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button2.Enabled = false;
            button2.BackColor = Color.Gray;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string girilenIsim = comboBox1.Text.Trim();

            if (girilenIsim == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı yazın!", "Uyarı");
                return;
            }

            // İsim zaten listede var mı kontrol et
            bool kayitliMi = false;
            foreach (string isim in comboBox1.Items)
            {
                if (isim.ToLower() == girilenIsim.ToLower())
                {
                    kayitliMi = true;
                    break;
                }
            }

            if (kayitliMi)
            {
                MessageBox.Show("Bu kullanıcı zaten kayıtlı!");
            }
            else
            {
                comboBox1.Items.Add(girilenIsim);
                MessageBox.Show("Kullanıcı kaydedildi!");
            }

            button2.Enabled = true; // Başlat butonunu aktif et
        }





        private void button2_Click(object sender, EventArgs e)
        {
            Form2 AdamAsmacaOyunu = new Form2();
            AdamAsmacaOyunu.Show();
            this.Hide();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



            


        
    
