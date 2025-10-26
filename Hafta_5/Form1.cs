using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hafta_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        struct kitap
        {
            public string kitapadi;
            public string yazaradi;
            public decimal fiyat;
        }

        public decimal kdv
        {
            get
            {
                decimal deger;
                deger = (Decimal)fiyat * 0.15M;
                return deger;
            }
        }

        public decimal kitaptoplam
        {
            get
            {
                decimal deger;
                deger = fiyat + kdv;
                return deger;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            kitap yeni = new kitap();
            yeni.kitapadi = textBox1.Text;
            yeni.yazaradi = textBox2.Text;
            yeni.fiyat = Convert.ToDecimal(textBox3.Text);
            textBox4.Text = yeni.kdv.ToString();
            textBox5.Text = yeni.kitaptoplam.ToString();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox4.Enabled = false;
            textBox5.Enabled = false;
        }
    }
}
