using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hafta_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[] dizi = new int[5];
        int[,] matris = new int[2, 3];
        int[][] jagged = new int[3][];
        int dizi_count = 0;
        int satir_ind
        private void button1_Click(object sender, EventArgs e)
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
                MessageBox.Show("dizi indisi aşıldı", "Uyarı");
            }
        }
        private void btn_dizi_get_Click(object sender, EventArgs e) {
            int indis = 0;
            int dizideki_deger;
            indis =
                }

        private void button5_Click(object sender, EventArgs e)
        {
            int deger;
            deger=Convert.ToInt32(txt_matris.Text);
            if (satir_ind <= matris.GetUpperBound(0) && sutun_ind <= matris.GetLowerBound(1))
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
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
