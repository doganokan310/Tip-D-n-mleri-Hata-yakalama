using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tip_Dönüşümleri_Hata_yakalama
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiriş_Click(object sender, EventArgs e)
        {
            string a = txtGiris.Text;
            MessageBox.Show(a);
            int sayi = Convert.ToInt32(txtGiris.Text);
            int sonuc = sayi + sayi;
            MessageBox.Show(sonuc.ToString());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTopla_Click(object sender, EventArgs e)
        {
            int sayi1 = Convert.ToInt32(txtGiris.Text);
            int sayi2 = Convert.ToInt32(txtGırıs2.Text);
            int sonuç = sayi1 + sayi2;
            int sonuc2 = sayi1 - sayi2;
            int sonuc3 = sayi1 * sayi2;
            int sonuc4 = sayi1 / sayi2;
            MessageBox.Show(sonuç.ToString());
            double ondalikliSayi = Convert.ToDouble(txtGiris.Text);
            byte byteSayi = Convert.ToByte(txtGiris.Text);
            float flotaSayi = Convert.ToSingle(txtGiris.Text);
            try
            {
                
            }
            catch
            {
                
            }