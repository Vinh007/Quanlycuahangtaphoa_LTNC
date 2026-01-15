namespace GUI
{
    partial class Login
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
            label1 = new Label();
            grbthongtin = new GroupBox();
            btnthoat = new Button();
            btndangnhap = new Button();
            txtmatkhau = new TextBox();
            lblmatkhau = new Label();
            txttaikhoan = new TextBox();
            lbltaikhoan = new Label();
            pictureBox1 = new PictureBox();
            grbthongtin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DeepSkyBlue;
            label1.Location = new Point(404, 42);
            label1.Name = "label1";
            label1.Size = new Size(366, 38);
            label1.TabIndex = 0;
            label1.Text = "Grocery store management";
            // 
            // grbthongtin
            // 
            grbthongtin.Controls.Add(btnthoat);
            grbthongtin.Controls.Add(btndangnhap);
            grbthongtin.Controls.Add(txtmatkhau);
            grbthongtin.Controls.Add(lblmatkhau);
            grbthongtin.Controls.Add(txttaikhoan);
            grbthongtin.Controls.Add(lbltaikhoan);
            grbthongtin.Location = new Point(414, 148);
            grbthongtin.Name = "grbthongtin";
            grbthongtin.Size = new Size(651, 262);
            grbthongtin.TabIndex = 1;
            grbthongtin.TabStop = false;
            grbthongtin.Text = "Thong tin dang nhap";
            // 
            // btnthoat
            // 
            btnthoat.Location = new Point(484, 194);
            btnthoat.Name = "btnthoat";
            btnthoat.Size = new Size(112, 42);
            btnthoat.TabIndex = 5;
            btnthoat.Text = "Thoat";
            btnthoat.UseVisualStyleBackColor = true;
            btnthoat.Click += btnthoat_Click;
            // 
            // btndangnhap
            // 
            btndangnhap.Location = new Point(199, 194);
            btndangnhap.Name = "btndangnhap";
            btndangnhap.Size = new Size(112, 42);
            btndangnhap.TabIndex = 4;
            btndangnhap.Text = "Dang nhap";
            btndangnhap.UseVisualStyleBackColor = true;
            btndangnhap.Click += btndangnhap_Click;
            // 
            // txtmatkhau
            // 
            txtmatkhau.Location = new Point(199, 129);
            txtmatkhau.Name = "txtmatkhau";
            txtmatkhau.Size = new Size(397, 31);
            txtmatkhau.TabIndex = 3;
            // 
            // lblmatkhau
            // 
            lblmatkhau.AutoSize = true;
            lblmatkhau.Location = new Point(71, 132);
            lblmatkhau.Name = "lblmatkhau";
            lblmatkhau.Size = new Size(91, 25);
            lblmatkhau.TabIndex = 2;
            lblmatkhau.Text = "Mat Khau:";
            // 
            // txttaikhoan
            // 
            txttaikhoan.Location = new Point(199, 68);
            txttaikhoan.Name = "txttaikhoan";
            txttaikhoan.Size = new Size(397, 31);
            txttaikhoan.TabIndex = 1;
            txttaikhoan.TextChanged += txttaikhoan_TextChanged;
            // 
            // lbltaikhoan
            // 
            lbltaikhoan.AutoSize = true;
            lbltaikhoan.Location = new Point(71, 71);
            lbltaikhoan.Name = "lbltaikhoan";
            lbltaikhoan.Size = new Size(91, 25);
            lbltaikhoan.TabIndex = 0;
            lbltaikhoan.Text = "Tai Khoan:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.login;
            pictureBox1.Location = new Point(110, 159);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(248, 251);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1108, 534);
            Controls.Add(pictureBox1);
            Controls.Add(grbthongtin);
            Controls.Add(label1);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            grbthongtin.ResumeLayout(false);
            grbthongtin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grbthongtin;
        private TextBox txtmatkhau;
        private Label lblmatkhau;
        private TextBox txttaikhoan;
        private Label lbltaikhoan;
        private PictureBox pictureBox1;
        private Button btnthoat;
        private Button btndangnhap;
    }
}