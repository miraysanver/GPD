using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hafta__4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[] dizi = new int[5]; // dizi en fazla 5 eleman tutabilir
        int[,] matris = new int[2, 3]; // bu da 2 satır 3 sütun 6 eleman
        int[][] jagged = new int[3][]; // bu da 3 satır
        int dizi_count = 0;
        int satir_ind = 0, sutun_ind = 0;

        private void btn_dizi_Click(object sender, EventArgs e)
        {
            int deger;
            deger = Convert.ToInt32(txt_dizi.Text);
            if (dizi_count < dizi.Length)
            {
                dizi[dizi_count] = deger;
                lst_dizi.Items.Add(dizi[dizi_count].ToString());
                dizi_count++;
                txt_dizi.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Dizinin indis sınırı aşıldı.", "Uyarı");
            }
        }

        private void btn_dizi_get_Click(object sender, EventArgs e)
        {
            int indis = 0;
            int dizideki_deger;
            indis = Convert.ToInt32(txt_dizi_indis.Text);
            if (indis < dizi.Length)
            {
                dizideki_deger = dizi[indis];
                lbl_dizi.Text = dizideki_deger.ToString();
            }
            else
            {
                MessageBox.Show("Dizinin indis sınırı aşıldı.", "Uyarı");
            }
        }

        private void lst_dizi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_matris_Click(object sender, EventArgs e)
        {
            int deger;
            deger = Convert.ToInt32(txt_matris.Text);
            if (satir_ind <= matris.GetUpperBound(0) && sutun_ind <= matris.GetUpperBound(1))
            {
                matris[satir_ind, sutun_ind] = deger;
                lst_matris.Items.Add(deger);
                if (sutun_ind == matris.GetUpperBound(1))
                {
                    sutun_ind = 0;
                    if (satir_ind <= matris.GetLength(0))
                    {
                        satir_ind++;
                    }
                }
                else
                {
                    sutun_ind++;
                }
            }
            else
            {
                MessageBox.Show("İndis sınırı aşıldı.", "Uyarı");
            }
        }
    }
}
