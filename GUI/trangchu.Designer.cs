namespace GUI
{
    partial class trangchu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(trangchu));
            grbtch = new GroupBox();
            lblcuahang = new Label();
            pictureBox1 = new PictureBox();
            btndangxuat = new Button();
            grbchucnang = new GroupBox();
            btnqlnk = new Button();
            btnqlhdn = new Button();
            btnthongke = new Button();
            btnqlhdb = new Button();
            btnqlkhoh = new Button();
            btnqlncc = new Button();
            btnqlkh = new Button();
            label1 = new Label();
            grbmain = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            pictureBox6 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            lbldoanhthu = new Label();
            txtdoanhthu = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            txtloinhuan = new TextBox();
            lblloinhuan = new Label();
            grbtch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grbchucnang.SuspendLayout();
            grbmain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // grbtch
            // 
            grbtch.Controls.Add(lblcuahang);
            grbtch.Controls.Add(pictureBox1);
            grbtch.Location = new Point(12, 12);
            grbtch.Name = "grbtch";
            grbtch.Size = new Size(324, 101);
            grbtch.TabIndex = 0;
            grbtch.TabStop = false;
            // 
            // lblcuahang
            // 
            lblcuahang.AutoSize = true;
            lblcuahang.ForeColor = Color.Goldenrod;
            lblcuahang.Location = new Point(110, 43);
            lblcuahang.Name = "lblcuahang";
            lblcuahang.Size = new Size(168, 25);
            lblcuahang.TabIndex = 1;
            lblcuahang.Text = "Tap Hoa Tu Phuong";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(65, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btndangxuat
            // 
            btndangxuat.Location = new Point(969, 738);
            btndangxuat.Name = "btndangxuat";
            btndangxuat.Size = new Size(120, 38);
            btndangxuat.TabIndex = 1;
            btndangxuat.Text = "Dang xuat";
            btndangxuat.UseVisualStyleBackColor = true;
            btndangxuat.Click += btndangxuat_Click;
            // 
            // grbchucnang
            // 
            grbchucnang.Controls.Add(btnqlnk);
            grbchucnang.Controls.Add(btnqlhdn);
            grbchucnang.Controls.Add(btnthongke);
            grbchucnang.Controls.Add(btnqlhdb);
            grbchucnang.Controls.Add(btnqlkhoh);
            grbchucnang.Controls.Add(btnqlncc);
            grbchucnang.Controls.Add(btnqlkh);
            grbchucnang.Controls.Add(label1);
            grbchucnang.Location = new Point(18, 140);
            grbchucnang.Name = "grbchucnang";
            grbchucnang.Size = new Size(220, 575);
            grbchucnang.TabIndex = 2;
            grbchucnang.TabStop = false;
            grbchucnang.Text = "Chuc nang";
            grbchucnang.Enter += grbchucnang_Enter;
            // 
            // btnqlnk
            // 
            btnqlnk.Location = new Point(6, 111);
            btnqlnk.Name = "btnqlnk";
            btnqlnk.Size = new Size(208, 41);
            btnqlnk.TabIndex = 6;
            btnqlnk.Text = "Quan ly nhap kho";
            btnqlnk.UseVisualStyleBackColor = true;
            btnqlnk.Click += btnqlnk_Click;
            // 
            // btnqlhdn
            // 
            btnqlhdn.Location = new Point(6, 379);
            btnqlhdn.Name = "btnqlhdn";
            btnqlhdn.Size = new Size(208, 41);
            btnqlhdn.TabIndex = 5;
            btnqlhdn.Text = "Quan ly hoa don nhap";
            btnqlhdn.UseVisualStyleBackColor = true;
            btnqlhdn.Click += btnqlhdn_Click;
            // 
            // btnthongke
            // 
            btnthongke.Location = new Point(6, 513);
            btnthongke.Name = "btnthongke";
            btnthongke.Size = new Size(208, 41);
            btnthongke.TabIndex = 4;
            btnthongke.Text = "Thong ke";
            btnthongke.UseVisualStyleBackColor = true;
            btnthongke.Click += btnthongke_Click;
            // 
            // btnqlhdb
            // 
            btnqlhdb.Location = new Point(6, 446);
            btnqlhdb.Name = "btnqlhdb";
            btnqlhdb.Size = new Size(208, 41);
            btnqlhdb.TabIndex = 4;
            btnqlhdb.Text = "Quan ly hoa don ban";
            btnqlhdb.UseVisualStyleBackColor = true;
            btnqlhdb.Click += btnqlhdb_Click;
            // 
            // btnqlkhoh
            // 
            btnqlkhoh.Location = new Point(6, 178);
            btnqlkhoh.Name = "btnqlkhoh";
            btnqlkhoh.Size = new Size(208, 41);
            btnqlkhoh.TabIndex = 1;
            btnqlkhoh.Text = "Quan ly kho hang";
            btnqlkhoh.UseVisualStyleBackColor = true;
            btnqlkhoh.Click += btnqlkhoh_Click;
            // 
            // btnqlncc
            // 
            btnqlncc.Location = new Point(6, 312);
            btnqlncc.Name = "btnqlncc";
            btnqlncc.Size = new Size(208, 41);
            btnqlncc.TabIndex = 3;
            btnqlncc.Text = "Quan ly nha cung cap";
            btnqlncc.UseVisualStyleBackColor = true;
            btnqlncc.Click += btnqlncc_Click;
            // 
            // btnqlkh
            // 
            btnqlkh.Location = new Point(6, 245);
            btnqlkh.Name = "btnqlkh";
            btnqlkh.Size = new Size(208, 41);
            btnqlkh.TabIndex = 2;
            btnqlkh.Text = "Quan ly khach hang";
            btnqlkh.UseVisualStyleBackColor = true;
            btnqlkh.Click += btnqlkh_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ActiveBorder;
            label1.Font = new Font("Showcard Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(6, 30);
            label1.Name = "label1";
            label1.Size = new Size(208, 63);
            label1.TabIndex = 0;
            label1.Text = "HOME";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // grbmain
            // 
            grbmain.BackColor = SystemColors.ButtonHighlight;
            grbmain.Controls.Add(label5);
            grbmain.Controls.Add(label4);
            grbmain.Controls.Add(pictureBox6);
            grbmain.Controls.Add(label3);
            grbmain.Controls.Add(label2);
            grbmain.Controls.Add(pictureBox5);
            grbmain.Controls.Add(pictureBox4);
            grbmain.Controls.Add(pictureBox3);
            grbmain.Controls.Add(pictureBox2);
            grbmain.Location = new Point(244, 140);
            grbmain.Name = "grbmain";
            grbmain.Size = new Size(845, 575);
            grbmain.TabIndex = 3;
            grbmain.TabStop = false;
            grbmain.Text = "Shoptaphoatuphuong.com";
            // 
            // label5
            // 
            label5.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Coral;
            label5.Location = new Point(616, 30);
            label5.Name = "label5";
            label5.Size = new Size(223, 44);
            label5.TabIndex = 8;
            label5.Text = "UY TIN - CHAT LUONG";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(739, 459);
            label4.Name = "label4";
            label4.Size = new Size(106, 100);
            label4.TabIndex = 7;
            label4.Text = "- Giao hang\r\n   hoa toc\r\n- Free ship\r\n- Toan quoc";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(616, 461);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(117, 108);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 6;
            pictureBox6.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(739, 329);
            label3.Name = "label3";
            label3.Size = new Size(102, 50);
            label3.TabIndex = 5;
            label3.Text = "- Hotline\r\n097511668";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(739, 203);
            label2.Name = "label2";
            label2.Size = new Size(102, 100);
            label2.TabIndex = 4;
            label2.Text = "- Cham soc\r\n   chu dao \r\n- Tu van \r\n   free 24/7\r\n";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(616, 333);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(117, 108);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(616, 205);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(117, 108);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.camket;
            pictureBox3.Location = new Point(616, 77);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(223, 108);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(6, 30);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(604, 539);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // lbldoanhthu
            // 
            lbldoanhthu.AutoSize = true;
            lbldoanhthu.Location = new Point(757, 30);
            lbldoanhthu.Name = "lbldoanhthu";
            lbldoanhthu.Size = new Size(100, 25);
            lbldoanhthu.TabIndex = 6;
            lbldoanhthu.Text = "Doanh thu:";
            // 
            // txtdoanhthu
            // 
            txtdoanhthu.Location = new Point(864, 24);
            txtdoanhthu.Name = "txtdoanhthu";
            txtdoanhthu.ReadOnly = true;
            txtdoanhthu.Size = new Size(225, 31);
            txtdoanhthu.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(381, 29);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(331, 31);
            dateTimePicker1.TabIndex = 8;
            // 
            // txtloinhuan
            // 
            txtloinhuan.Location = new Point(864, 85);
            txtloinhuan.Name = "txtloinhuan";
            txtloinhuan.ReadOnly = true;
            txtloinhuan.Size = new Size(225, 31);
            txtloinhuan.TabIndex = 10;
            // 
            // lblloinhuan
            // 
            lblloinhuan.AutoSize = true;
            lblloinhuan.Location = new Point(758, 91);
            lblloinhuan.Name = "lblloinhuan";
            lblloinhuan.Size = new Size(93, 25);
            lblloinhuan.TabIndex = 9;
            lblloinhuan.Text = "Loi nhuan:";
            // 
            // trangchu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 804);
            Controls.Add(txtloinhuan);
            Controls.Add(lblloinhuan);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtdoanhthu);
            Controls.Add(lbldoanhthu);
            Controls.Add(grbmain);
            Controls.Add(grbchucnang);
            Controls.Add(btndangxuat);
            Controls.Add(grbtch);
            Name = "trangchu";
            Text = "trangchu";
            Load += trangchu_Load;
            grbtch.ResumeLayout(false);
            grbtch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grbchucnang.ResumeLayout(false);
            grbmain.ResumeLayout(false);
            grbmain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbtch;
        private Label lblcuahang;
        private PictureBox pictureBox1;
        private Button btndangxuat;
        private GroupBox grbchucnang;
        private GroupBox grbmain;
        private PictureBox pictureBox2;
        private Label label1;
        private Button btnqlkh;
        private Button btnqlkhoh;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label2;
        private PictureBox pictureBox5;
        private Label label3;
        private Button btnthongke;
        private Button btnqlncc;
        private Button btnqlhdb;
        private Button btnqlhdn;
        private Label lbldoanhthu;
        private TextBox txtdoanhthu;
        private Button btnqlnk;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private PictureBox pictureBox6;
        private Label label5;
        private TextBox txtloinhuan;
        private Label lblloinhuan;
    }
}