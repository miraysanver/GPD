namespace Hafta__4
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_dizi = new System.Windows.Forms.TextBox();
            this.txt_matris = new System.Windows.Forms.TextBox();
            this.txt_jagged = new System.Windows.Forms.TextBox();
            this.btn_dizi = new System.Windows.Forms.Button();
            this.btn_matris = new System.Windows.Forms.Button();
            this.btn_jagged = new System.Windows.Forms.Button();
            this.lst_dizi = new System.Windows.Forms.ListBox();
            this.lst_matris = new System.Windows.Forms.ListBox();
            this.lst_jagged = new System.Windows.Forms.ListBox();
            this.txt_dizi_indis = new System.Windows.Forms.TextBox();
            this.txt_matris_indis = new System.Windows.Forms.TextBox();
            this.txt_jagged_indis = new System.Windows.Forms.TextBox();
            this.lbl_dizi = new System.Windows.Forms.Label();
            this.lbl_matris = new System.Windows.Forms.Label();
            this.lbl_jagged = new System.Windows.Forms.Label();
            this.btn_dizi_get = new System.Windows.Forms.Button();
            this.btn_matris_get = new System.Windows.Forms.Button();
            this.btn_jagged_indis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_dizi
            // 
            this.txt_dizi.Location = new System.Drawing.Point(47, 72);
            this.txt_dizi.Name = "txt_dizi";
            this.txt_dizi.Size = new System.Drawing.Size(100, 22);
            this.txt_dizi.TabIndex = 0;
            // 
            // txt_matris
            // 
            this.txt_matris.Location = new System.Drawing.Point(47, 296);
            this.txt_matris.Name = "txt_matris";
            this.txt_matris.Size = new System.Drawing.Size(100, 22);
            this.txt_matris.TabIndex = 1;
            // 
            // txt_jagged
            // 
            this.txt_jagged.Location = new System.Drawing.Point(47, 518);
            this.txt_jagged.Name = "txt_jagged";
            this.txt_jagged.Size = new System.Drawing.Size(100, 22);
            this.txt_jagged.TabIndex = 2;
            // 
            // btn_dizi
            // 
            this.btn_dizi.Location = new System.Drawing.Point(220, 59);
            this.btn_dizi.Name = "btn_dizi";
            this.btn_dizi.Size = new System.Drawing.Size(88, 55);
            this.btn_dizi.TabIndex = 3;
            this.btn_dizi.Text = "diziye kaydet";
            this.btn_dizi.UseVisualStyleBackColor = true;
            this.btn_dizi.Click += new System.EventHandler(this.btn_dizi_Click);
            // 
            // btn_matris
            // 
            this.btn_matris.Location = new System.Drawing.Point(220, 289);
            this.btn_matris.Name = "btn_matris";
            this.btn_matris.Size = new System.Drawing.Size(94, 57);
            this.btn_matris.TabIndex = 4;
            this.btn_matris.Text = "matrise kaydet";
            this.btn_matris.UseVisualStyleBackColor = true;
            this.btn_matris.Click += new System.EventHandler(this.btn_matris_Click);
            // 
            // btn_jagged
            // 
            this.btn_jagged.Location = new System.Drawing.Point(220, 502);
            this.btn_jagged.Name = "btn_jagged";
            this.btn_jagged.Size = new System.Drawing.Size(81, 57);
            this.btn_jagged.TabIndex = 5;
            this.btn_jagged.Text = "jaggeda kaydet";
            this.btn_jagged.UseVisualStyleBackColor = true;
            // 
            // lst_dizi
            // 
            this.lst_dizi.FormattingEnabled = true;
            this.lst_dizi.ItemHeight = 16;
            this.lst_dizi.Location = new System.Drawing.Point(402, 43);
            this.lst_dizi.Name = "lst_dizi";
            this.lst_dizi.Size = new System.Drawing.Size(120, 84);
            this.lst_dizi.TabIndex = 6;
            this.lst_dizi.SelectedIndexChanged += new System.EventHandler(this.lst_dizi_SelectedIndexChanged);
            // 
            // lst_matris
            // 
            this.lst_matris.FormattingEnabled = true;
            this.lst_matris.ItemHeight = 16;
            this.lst_matris.Location = new System.Drawing.Point(402, 268);
            this.lst_matris.Name = "lst_matris";
            this.lst_matris.Size = new System.Drawing.Size(120, 84);
            this.lst_matris.TabIndex = 7;
            // 
            // lst_jagged
            // 
            this.lst_jagged.FormattingEnabled = true;
            this.lst_jagged.ItemHeight = 16;
            this.lst_jagged.Location = new System.Drawing.Point(402, 491);
            this.lst_jagged.Name = "lst_jagged";
            this.lst_jagged.Size = new System.Drawing.Size(120, 84);
            this.lst_jagged.TabIndex = 8;
            // 
            // txt_dizi_indis
            // 
            this.txt_dizi_indis.Location = new System.Drawing.Point(594, 72);
            this.txt_dizi_indis.Name = "txt_dizi_indis";
            this.txt_dizi_indis.Size = new System.Drawing.Size(100, 22);
            this.txt_dizi_indis.TabIndex = 9;
            // 
            // txt_matris_indis
            // 
            this.txt_matris_indis.Location = new System.Drawing.Point(594, 309);
            this.txt_matris_indis.Name = "txt_matris_indis";
            this.txt_matris_indis.Size = new System.Drawing.Size(100, 22);
            this.txt_matris_indis.TabIndex = 10;
            // 
            // txt_jagged_indis
            // 
            this.txt_jagged_indis.Location = new System.Drawing.Point(594, 519);
            this.txt_jagged_indis.Name = "txt_jagged_indis";
            this.txt_jagged_indis.Size = new System.Drawing.Size(100, 22);
            this.txt_jagged_indis.TabIndex = 11;
            // 
            // lbl_dizi
            // 
            this.lbl_dizi.AutoSize = true;
            this.lbl_dizi.Location = new System.Drawing.Point(902, 78);
            this.lbl_dizi.Name = "lbl_dizi";
            this.lbl_dizi.Size = new System.Drawing.Size(44, 16);
            this.lbl_dizi.TabIndex = 12;
            this.lbl_dizi.Text = "label1";
            // 
            // lbl_matris
            // 
            this.lbl_matris.AutoSize = true;
            this.lbl_matris.Location = new System.Drawing.Point(902, 323);
            this.lbl_matris.Name = "lbl_matris";
            this.lbl_matris.Size = new System.Drawing.Size(44, 16);
            this.lbl_matris.TabIndex = 13;
            this.lbl_matris.Text = "label2";
            // 
            // lbl_jagged
            // 
            this.lbl_jagged.AutoSize = true;
            this.lbl_jagged.Location = new System.Drawing.Point(902, 522);
            this.lbl_jagged.Name = "lbl_jagged";
            this.lbl_jagged.Size = new System.Drawing.Size(44, 16);
            this.lbl_jagged.TabIndex = 14;
            this.lbl_jagged.Text = "label3";
            // 
            // btn_dizi_get
            // 
            this.btn_dizi_get.Location = new System.Drawing.Point(754, 60);
            this.btn_dizi_get.Name = "btn_dizi_get";
            this.btn_dizi_get.Size = new System.Drawing.Size(88, 52);
            this.btn_dizi_get.TabIndex = 15;
            this.btn_dizi_get.Text = "diziden getir";
            this.btn_dizi_get.UseVisualStyleBackColor = true;
            this.btn_dizi_get.Click += new System.EventHandler(this.btn_dizi_get_Click);
            // 
            // btn_matris_get
            // 
            this.btn_matris_get.Location = new System.Drawing.Point(745, 294);
            this.btn_matris_get.Name = "btn_matris_get";
            this.btn_matris_get.Size = new System.Drawing.Size(97, 53);
            this.btn_matris_get.TabIndex = 16;
            this.btn_matris_get.Text = "matristen getir";
            this.btn_matris_get.UseVisualStyleBackColor = true;
            // 
            // btn_jagged_indis
            // 
            this.btn_jagged_indis.Location = new System.Drawing.Point(745, 506);
            this.btn_jagged_indis.Name = "btn_jagged_indis";
            this.btn_jagged_indis.Size = new System.Drawing.Size(106, 53);
            this.btn_jagged_indis.TabIndex = 17;
            this.btn_jagged_indis.Text = "jaggeddan getir";
            this.btn_jagged_indis.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1004, 616);
            this.Controls.Add(this.btn_jagged_indis);
            this.Controls.Add(this.btn_matris_get);
            this.Controls.Add(this.btn_dizi_get);
            this.Controls.Add(this.lbl_jagged);
            this.Controls.Add(this.lbl_matris);
            this.Controls.Add(this.lbl_dizi);
            this.Controls.Add(this.txt_jagged_indis);
            this.Controls.Add(this.txt_matris_indis);
            this.Controls.Add(this.txt_dizi_indis);
            this.Controls.Add(this.lst_jagged);
            this.Controls.Add(this.lst_matris);
            this.Controls.Add(this.lst_dizi);
            this.Controls.Add(this.btn_jagged);
            this.Controls.Add(this.btn_matris);
            this.Controls.Add(this.btn_dizi);
            this.Controls.Add(this.txt_jagged);
            this.Controls.Add(this.txt_matris);
            this.Controls.Add(this.txt_dizi);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_dizi;
        private System.Windows.Forms.TextBox txt_matris;
        private System.Windows.Forms.TextBox txt_jagged;
        private System.Windows.Forms.Button btn_dizi;
        private System.Windows.Forms.Button btn_matris;
        private System.Windows.Forms.Button btn_jagged;
        private System.Windows.Forms.ListBox lst_dizi;
        private System.Windows.Forms.ListBox lst_matris;
        private System.Windows.Forms.ListBox lst_jagged;
        private System.Windows.Forms.TextBox txt_dizi_indis;
        private System.Windows.Forms.TextBox txt_matris_indis;
        private System.Windows.Forms.TextBox txt_jagged_indis;
        private System.Windows.Forms.Label lbl_dizi;
        private System.Windows.Forms.Label lbl_matris;
        private System.Windows.Forms.Label lbl_jagged;
        private System.Windows.Forms.Button btn_dizi_get;
        private System.Windows.Forms.Button btn_matris_get;
        private System.Windows.Forms.Button btn_jagged_indis;
    }
}

