namespace GUI
{
    partial class Purchase_Invoice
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
            btnback = new Button();
            lblqlncc = new Label();
            groupBox1 = new GroupBox();
            dthdnh = new DateTimePicker();
            lblngayhdnh = new Label();
            cbbmasphdnh = new ComboBox();
            txtdonvihdnh = new TextBox();
            nbrsolghdnh = new NumericUpDown();
            lblsolghdnh = new Label();
            txttensphdnh = new TextBox();
            lblmncchdnh = new Label();
            txtgianhaphdnh = new TextBox();
            lblgianhaphdnh = new Label();
            cbbmncchdnh = new ComboBox();
            txttncchdnh = new TextBox();
            lbltncchdnh = new Label();
            txtchiphihdnh = new TextBox();
            lblchiphihdnh = new Label();
            lblmasphdnh = new Label();
            txttimkiemhdnh = new TextBox();
            lbltensphdnh = new Label();
            lbltimkiemhdnh = new Label();
            txtmahdnh = new TextBox();
            lbldonvihdnh = new Label();
            lblmahdnh = new Label();
            groupBox2 = new GroupBox();
            dgvtthdnh = new DataGridView();
            btnclearhdnh = new Button();
            btnxoahdnh = new Button();
            btnsuahdnh = new Button();
            btnluuhdnh = new Button();
            btnthemhdnh = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nbrsolghdnh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvtthdnh).BeginInit();
            SuspendLayout();
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(13, 6);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 26;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(428, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(228, 38);
            lblqlncc.TabIndex = 25;
            lblqlncc.Text = "Purchase Invoice";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dthdnh);
            groupBox1.Controls.Add(lblngayhdnh);
            groupBox1.Controls.Add(cbbmasphdnh);
            groupBox1.Controls.Add(txtdonvihdnh);
            groupBox1.Controls.Add(nbrsolghdnh);
            groupBox1.Controls.Add(lblsolghdnh);
            groupBox1.Controls.Add(txttensphdnh);
            groupBox1.Controls.Add(lblmncchdnh);
            groupBox1.Controls.Add(txtgianhaphdnh);
            groupBox1.Controls.Add(lblgianhaphdnh);
            groupBox1.Controls.Add(cbbmncchdnh);
            groupBox1.Controls.Add(txttncchdnh);
            groupBox1.Controls.Add(lbltncchdnh);
            groupBox1.Controls.Add(txtchiphihdnh);
            groupBox1.Controls.Add(lblchiphihdnh);
            groupBox1.Controls.Add(lblmasphdnh);
            groupBox1.Controls.Add(txttimkiemhdnh);
            groupBox1.Controls.Add(lbltensphdnh);
            groupBox1.Controls.Add(lbltimkiemhdnh);
            groupBox1.Controls.Add(txtmahdnh);
            groupBox1.Controls.Add(lbldonvihdnh);
            groupBox1.Controls.Add(lblmahdnh);
            groupBox1.Location = new Point(13, 85);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1113, 366);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hoa don phieu nhap";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // dthdnh
            // 
            dthdnh.Format = DateTimePickerFormat.Short;
            dthdnh.Location = new Point(900, 315);
            dthdnh.Name = "dthdnh";
            dthdnh.Size = new Size(207, 31);
            dthdnh.TabIndex = 29;
            // 
            // lblngayhdnh
            // 
            lblngayhdnh.AutoSize = true;
            lblngayhdnh.Location = new Point(730, 319);
            lblngayhdnh.Name = "lblngayhdnh";
            lblngayhdnh.Size = new Size(164, 25);
            lblngayhdnh.TabIndex = 40;
            lblngayhdnh.Text = "Ngay lap hoa don :";
            // 
            // cbbmasphdnh
            // 
            cbbmasphdnh.FormattingEnabled = true;
            cbbmasphdnh.Location = new Point(83, 132);
            cbbmasphdnh.Name = "cbbmasphdnh";
            cbbmasphdnh.Size = new Size(162, 33);
            cbbmasphdnh.TabIndex = 39;
            cbbmasphdnh.SelectedIndexChanged += cbbmasphdnh_SelectedIndexChanged;
            // 
            // txtdonvihdnh
            // 
            txtdonvihdnh.Location = new Point(83, 222);
            txtdonvihdnh.Name = "txtdonvihdnh";
            txtdonvihdnh.ReadOnly = true;
            txtdonvihdnh.Size = new Size(162, 31);
            txtdonvihdnh.TabIndex = 38;
            // 
            // nbrsolghdnh
            // 
            nbrsolghdnh.Location = new Point(900, 42);
            nbrsolghdnh.Name = "nbrsolghdnh";
            nbrsolghdnh.ReadOnly = true;
            nbrsolghdnh.Size = new Size(207, 31);
            nbrsolghdnh.TabIndex = 31;
            // 
            // lblsolghdnh
            // 
            lblsolghdnh.AutoSize = true;
            lblsolghdnh.Location = new Point(806, 48);
            lblsolghdnh.Name = "lblsolghdnh";
            lblsolghdnh.Size = new Size(88, 25);
            lblsolghdnh.TabIndex = 23;
            lblsolghdnh.Text = "So luong:";
            // 
            // txttensphdnh
            // 
            txttensphdnh.Location = new Point(437, 42);
            txttensphdnh.Name = "txttensphdnh";
            txttensphdnh.ReadOnly = true;
            txttensphdnh.Size = new Size(270, 31);
            txttensphdnh.TabIndex = 37;
            // 
            // lblmncchdnh
            // 
            lblmncchdnh.AutoSize = true;
            lblmncchdnh.Location = new Point(306, 223);
            lblmncchdnh.Name = "lblmncchdnh";
            lblmncchdnh.Size = new Size(152, 25);
            lblmncchdnh.TabIndex = 36;
            lblmncchdnh.Text = "Ma nha cung cap:";
            // 
            // txtgianhaphdnh
            // 
            txtgianhaphdnh.Location = new Point(97, 315);
            txtgianhaphdnh.Name = "txtgianhaphdnh";
            txtgianhaphdnh.ReadOnly = true;
            txtgianhaphdnh.Size = new Size(279, 31);
            txtgianhaphdnh.TabIndex = 27;
            // 
            // lblgianhaphdnh
            // 
            lblgianhaphdnh.AutoSize = true;
            lblgianhaphdnh.Location = new Point(5, 319);
            lblgianhaphdnh.Name = "lblgianhaphdnh";
            lblgianhaphdnh.Size = new Size(86, 25);
            lblgianhaphdnh.TabIndex = 18;
            lblgianhaphdnh.Text = "Gia nhap:";
            // 
            // cbbmncchdnh
            // 
            cbbmncchdnh.FormattingEnabled = true;
            cbbmncchdnh.Location = new Point(464, 223);
            cbbmncchdnh.Name = "cbbmncchdnh";
            cbbmncchdnh.Size = new Size(243, 33);
            cbbmncchdnh.TabIndex = 33;
            cbbmncchdnh.SelectedIndexChanged += cbbmncchdnh_SelectedIndexChanged;
            // 
            // txttncchdnh
            // 
            txttncchdnh.Location = new Point(464, 132);
            txttncchdnh.Name = "txttncchdnh";
            txttncchdnh.ReadOnly = true;
            txttncchdnh.Size = new Size(243, 31);
            txttncchdnh.TabIndex = 34;
            // 
            // lbltncchdnh
            // 
            lbltncchdnh.AutoSize = true;
            lbltncchdnh.Location = new Point(306, 134);
            lbltncchdnh.Name = "lbltncchdnh";
            lbltncchdnh.Size = new Size(153, 25);
            lbltncchdnh.TabIndex = 20;
            lbltncchdnh.Text = "Ten nha cung cap:";
            // 
            // txtchiphihdnh
            // 
            txtchiphihdnh.Location = new Point(900, 222);
            txtchiphihdnh.Name = "txtchiphihdnh";
            txtchiphihdnh.ReadOnly = true;
            txtchiphihdnh.Size = new Size(207, 31);
            txtchiphihdnh.TabIndex = 28;
            // 
            // lblchiphihdnh
            // 
            lblchiphihdnh.AutoSize = true;
            lblchiphihdnh.Location = new Point(823, 223);
            lblchiphihdnh.Name = "lblchiphihdnh";
            lblchiphihdnh.Size = new Size(71, 25);
            lblchiphihdnh.TabIndex = 22;
            lblchiphihdnh.Text = "Chi phí:";
            // 
            // lblmasphdnh
            // 
            lblmasphdnh.AutoSize = true;
            lblmasphdnh.Location = new Point(5, 134);
            lblmasphdnh.Name = "lblmasphdnh";
            lblmasphdnh.Size = new Size(66, 25);
            lblmasphdnh.TabIndex = 33;
            lblmasphdnh.Text = "Ma SP:";
            // 
            // txttimkiemhdnh
            // 
            txttimkiemhdnh.Location = new Point(900, 132);
            txttimkiemhdnh.Name = "txttimkiemhdnh";
            txttimkiemhdnh.Size = new Size(207, 31);
            txttimkiemhdnh.TabIndex = 30;
            txttimkiemhdnh.TextChanged += txttimkiemhdnh_TextChanged;
            // 
            // lbltensphdnh
            // 
            lbltensphdnh.AutoSize = true;
            lbltensphdnh.Location = new Point(306, 48);
            lbltensphdnh.Name = "lbltensphdnh";
            lbltensphdnh.Size = new Size(125, 25);
            lbltensphdnh.TabIndex = 17;
            lbltensphdnh.Text = "Ten san pham:";
            // 
            // lbltimkiemhdnh
            // 
            lbltimkiemhdnh.AutoSize = true;
            lbltimkiemhdnh.Location = new Point(806, 134);
            lbltimkiemhdnh.Name = "lbltimkiemhdnh";
            lbltimkiemhdnh.Size = new Size(88, 25);
            lbltimkiemhdnh.TabIndex = 29;
            lbltimkiemhdnh.Text = "Tim kiem:";
            // 
            // txtmahdnh
            // 
            txtmahdnh.Location = new Point(83, 42);
            txtmahdnh.Name = "txtmahdnh";
            txtmahdnh.Size = new Size(162, 31);
            txtmahdnh.TabIndex = 19;
            // 
            // lbldonvihdnh
            // 
            lbldonvihdnh.AutoSize = true;
            lbldonvihdnh.Location = new Point(5, 223);
            lbldonvihdnh.Name = "lbldonvihdnh";
            lbldonvihdnh.Size = new Size(73, 25);
            lbldonvihdnh.TabIndex = 21;
            lbldonvihdnh.Text = "Don vi: ";
            // 
            // lblmahdnh
            // 
            lblmahdnh.AutoSize = true;
            lblmahdnh.Location = new Point(5, 48);
            lblmahdnh.Name = "lblmahdnh";
            lblmahdnh.Size = new Size(72, 25);
            lblmahdnh.TabIndex = 16;
            lblmahdnh.Text = "Ma HD:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvtthdnh);
            groupBox2.Location = new Point(13, 477);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(832, 283);
            groupBox2.TabIndex = 28;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach hoa don nhap hang";
            // 
            // dgvtthdnh
            // 
            dgvtthdnh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvtthdnh.Location = new Point(6, 30);
            dgvtthdnh.Name = "dgvtthdnh";
            dgvtthdnh.RowHeadersWidth = 62;
            dgvtthdnh.Size = new Size(820, 247);
            dgvtthdnh.TabIndex = 0;
            dgvtthdnh.CellContentClick += dgvtthdnh_CellContentClick;
            // 
            // btnclearhdnh
            // 
            btnclearhdnh.Location = new Point(913, 661);
            btnclearhdnh.Name = "btnclearhdnh";
            btnclearhdnh.Size = new Size(112, 34);
            btnclearhdnh.TabIndex = 32;
            btnclearhdnh.Text = "Clear";
            btnclearhdnh.UseVisualStyleBackColor = true;
            btnclearhdnh.Click += btnclearhdnh_Click;
            // 
            // btnxoahdnh
            // 
            btnxoahdnh.Location = new Point(913, 603);
            btnxoahdnh.Name = "btnxoahdnh";
            btnxoahdnh.Size = new Size(112, 34);
            btnxoahdnh.TabIndex = 31;
            btnxoahdnh.Text = "Xoa";
            btnxoahdnh.UseVisualStyleBackColor = true;
            btnxoahdnh.Click += btnxoahdnh_Click;
            // 
            // btnsuahdnh
            // 
            btnsuahdnh.Location = new Point(913, 545);
            btnsuahdnh.Name = "btnsuahdnh";
            btnsuahdnh.Size = new Size(112, 34);
            btnsuahdnh.TabIndex = 30;
            btnsuahdnh.Text = "Sua";
            btnsuahdnh.UseVisualStyleBackColor = true;
            btnsuahdnh.Click += btnsuahdnh_Click;
            // 
            // btnluuhdnh
            // 
            btnluuhdnh.Location = new Point(913, 719);
            btnluuhdnh.Name = "btnluuhdnh";
            btnluuhdnh.Size = new Size(112, 34);
            btnluuhdnh.TabIndex = 33;
            btnluuhdnh.Text = "Luu";
            btnluuhdnh.UseVisualStyleBackColor = true;
            btnluuhdnh.Click += btnluuhdnh_Click;
            // 
            // btnthemhdnh
            // 
            btnthemhdnh.Location = new Point(913, 487);
            btnthemhdnh.Name = "btnthemhdnh";
            btnthemhdnh.Size = new Size(112, 34);
            btnthemhdnh.TabIndex = 34;
            btnthemhdnh.Text = "Them";
            btnthemhdnh.UseVisualStyleBackColor = true;
            btnthemhdnh.Click += btnthemhdnh_Click;
            // 
            // Purchase_Invoice
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 768);
            Controls.Add(btnthemhdnh);
            Controls.Add(btnluuhdnh);
            Controls.Add(btnclearhdnh);
            Controls.Add(btnxoahdnh);
            Controls.Add(btnsuahdnh);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnback);
            Controls.Add(lblqlncc);
            Name = "Purchase_Invoice";
            Text = "Purchase_Invoice";
            Load += Purchase_Invoice_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nbrsolghdnh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvtthdnh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnback;
        private Label lblqlncc;
        private GroupBox groupBox1;
        private NumericUpDown nbrsolghdnh;
        private TextBox txttimkiemhdnh;
        private Label lbltimkiemhdnh;
        private TextBox txtchiphihdnh;
        private TextBox txtgianhaphdnh;
        private TextBox txtdovisp;
        private TextBox txtmahdnh;
        private Label lbltncchdnh;
        private Label lblsolghdnh;
        private Label lblchiphihdnh;
        private Label lblgianhaphdnh;
        private Label lbldonvihdnh;
        private Label lbltensphdnh;
        private Label lblmahdnh;
        private TextBox txttncchdnh;
        private Label lblmasphdnh;
        private ComboBox cbbmncchdnh;
        private TextBox txttensphdnh;
        private Label lblmncchdnh;
        private TextBox txtdonvihdnh;
        private ComboBox cbbmasphdnh;
        private GroupBox groupBox2;
        private Label lblngayhdnh;
        private DateTimePicker dthdnh;
        private DataGridView dgvtthdnh;
        private Button btnclearhdnh;
        private Button btnxoahdnh;
        private Button btnsuahdnh;
        private Button btnluuhdnh;
        private Button btnthemhdnh;
    }
}