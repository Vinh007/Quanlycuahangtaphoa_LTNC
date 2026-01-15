namespace GUI
{
    partial class Products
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
            groupBox1 = new GroupBox();
            nbrtoithieusp = new NumericUpDown();
            cbbdonvisp = new ComboBox();
            nbrsolgsp = new NumericUpDown();
            txttimkiemsp = new TextBox();
            lbltimkiemsp = new Label();
            txtgianhapsp = new TextBox();
            txtgiabansp = new TextBox();
            txttensp = new TextBox();
            txtmasp = new TextBox();
            lbltoithieusp = new Label();
            lblsoluongsp = new Label();
            lblgiabansp = new Label();
            lblgianhapsp = new Label();
            lbldonvisp = new Label();
            lbltensp = new Label();
            lblmasp = new Label();
            lblqlncc = new Label();
            groupBox2 = new GroupBox();
            dgvttsp = new DataGridView();
            btnclearsp = new Button();
            btnxoasp = new Button();
            btnsuasp = new Button();
            btnthemsp = new Button();
            btnback = new Button();
            btnluusp = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nbrtoithieusp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nbrsolgsp).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvttsp).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nbrtoithieusp);
            groupBox1.Controls.Add(cbbdonvisp);
            groupBox1.Controls.Add(nbrsolgsp);
            groupBox1.Controls.Add(txttimkiemsp);
            groupBox1.Controls.Add(lbltimkiemsp);
            groupBox1.Controls.Add(txtgianhapsp);
            groupBox1.Controls.Add(txtgiabansp);
            groupBox1.Controls.Add(txttensp);
            groupBox1.Controls.Add(txtmasp);
            groupBox1.Controls.Add(lbltoithieusp);
            groupBox1.Controls.Add(lblsoluongsp);
            groupBox1.Controls.Add(lblgiabansp);
            groupBox1.Controls.Add(lblgianhapsp);
            groupBox1.Controls.Add(lbldonvisp);
            groupBox1.Controls.Add(lbltensp);
            groupBox1.Controls.Add(lblmasp);
            groupBox1.Location = new Point(12, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1129, 196);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhap hang vao kho";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // nbrtoithieusp
            // 
            nbrtoithieusp.Location = new Point(932, 52);
            nbrtoithieusp.Name = "nbrtoithieusp";
            nbrtoithieusp.Size = new Size(147, 31);
            nbrtoithieusp.TabIndex = 17;
            // 
            // cbbdonvisp
            // 
            cbbdonvisp.FormattingEnabled = true;
            cbbdonvisp.Location = new Point(73, 134);
            cbbdonvisp.Name = "cbbdonvisp";
            cbbdonvisp.Size = new Size(173, 33);
            cbbdonvisp.TabIndex = 16;
            // 
            // nbrsolgsp
            // 
            nbrsolgsp.Location = new Point(373, 136);
            nbrsolgsp.Name = "nbrsolgsp";
            nbrsolgsp.Size = new Size(147, 31);
            nbrsolgsp.TabIndex = 15;
            nbrsolgsp.ValueChanged += nbrsolgsp_ValueChanged;
            // 
            // txttimkiemsp
            // 
            txttimkiemsp.Location = new Point(932, 136);
            txttimkiemsp.Name = "txttimkiemsp";
            txttimkiemsp.Size = new Size(176, 31);
            txttimkiemsp.TabIndex = 14;
            txttimkiemsp.TextChanged += txttimkiemsp_TextChanged;
            // 
            // lbltimkiemsp
            // 
            lbltimkiemsp.AutoSize = true;
            lbltimkiemsp.Location = new Point(838, 139);
            lbltimkiemsp.Name = "lbltimkiemsp";
            lbltimkiemsp.Size = new Size(88, 25);
            lbltimkiemsp.TabIndex = 13;
            lbltimkiemsp.Text = "Tim kiem:";
            // 
            // txtgianhapsp
            // 
            txtgianhapsp.Location = new Point(627, 136);
            txtgianhapsp.Name = "txtgianhapsp";
            txtgianhapsp.Size = new Size(176, 31);
            txtgianhapsp.TabIndex = 11;
            // 
            // txtgiabansp
            // 
            txtgiabansp.Location = new Point(627, 52);
            txtgiabansp.Name = "txtgiabansp";
            txtgiabansp.Size = new Size(176, 31);
            txtgiabansp.TabIndex = 10;
            // 
            // txttensp
            // 
            txttensp.Location = new Point(327, 55);
            txttensp.Name = "txttensp";
            txttensp.Size = new Size(193, 31);
            txttensp.TabIndex = 8;
            // 
            // txtmasp
            // 
            txtmasp.Location = new Point(53, 52);
            txtmasp.Name = "txtmasp";
            txtmasp.Size = new Size(193, 31);
            txtmasp.TabIndex = 3;
            // 
            // lbltoithieusp
            // 
            lbltoithieusp.AutoSize = true;
            lbltoithieusp.Location = new Point(844, 55);
            lbltoithieusp.Name = "lbltoithieusp";
            lbltoithieusp.Size = new Size(82, 25);
            lbltoithieusp.TabIndex = 3;
            lbltoithieusp.Text = "Toi thieu:";
            // 
            // lblsoluongsp
            // 
            lblsoluongsp.AutoSize = true;
            lblsoluongsp.Location = new Point(279, 136);
            lblsoluongsp.Name = "lblsoluongsp";
            lblsoluongsp.Size = new Size(88, 25);
            lblsoluongsp.TabIndex = 6;
            lblsoluongsp.Text = "So luong:";
            // 
            // lblgiabansp
            // 
            lblgiabansp.AutoSize = true;
            lblgiabansp.Location = new Point(545, 58);
            lblgiabansp.Name = "lblgiabansp";
            lblgiabansp.Size = new Size(76, 25);
            lblgiabansp.TabIndex = 4;
            lblgiabansp.Text = "Gia ban:";
            // 
            // lblgianhapsp
            // 
            lblgianhapsp.AutoSize = true;
            lblgianhapsp.Location = new Point(535, 136);
            lblgianhapsp.Name = "lblgianhapsp";
            lblgianhapsp.Size = new Size(86, 25);
            lblgianhapsp.TabIndex = 2;
            lblgianhapsp.Text = "Gia nhap:";
            // 
            // lbldonvisp
            // 
            lbldonvisp.AutoSize = true;
            lbldonvisp.Location = new Point(6, 136);
            lbldonvisp.Name = "lbldonvisp";
            lbldonvisp.Size = new Size(73, 25);
            lbldonvisp.TabIndex = 3;
            lbldonvisp.Text = "Don vi: ";
            // 
            // lbltensp
            // 
            lbltensp.AutoSize = true;
            lbltensp.Location = new Point(279, 58);
            lbltensp.Name = "lbltensp";
            lbltensp.Size = new Size(42, 25);
            lbltensp.TabIndex = 1;
            lbltensp.Text = "Ten:";
            // 
            // lblmasp
            // 
            lblmasp.AutoSize = true;
            lblmasp.Location = new Point(6, 58);
            lblmasp.Name = "lblmasp";
            lblmasp.Size = new Size(41, 25);
            lblmasp.TabIndex = 0;
            lblmasp.Text = "Ma:";
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(468, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(193, 38);
            lblqlncc.TabIndex = 2;
            lblqlncc.Text = "Import goods";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvttsp);
            groupBox2.Location = new Point(16, 293);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(888, 273);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach san pham";
            // 
            // dgvttsp
            // 
            dgvttsp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvttsp.Location = new Point(6, 30);
            dgvttsp.Name = "dgvttsp";
            dgvttsp.RowHeadersWidth = 62;
            dgvttsp.Size = new Size(876, 237);
            dgvttsp.TabIndex = 0;
            dgvttsp.CellContentClick += dgvttsp_CellContentClick;
            // 
            // btnclearsp
            // 
            btnclearsp.Location = new Point(966, 474);
            btnclearsp.Name = "btnclearsp";
            btnclearsp.Size = new Size(112, 34);
            btnclearsp.TabIndex = 23;
            btnclearsp.Text = "Clear";
            btnclearsp.UseVisualStyleBackColor = true;
            btnclearsp.Click += btnclearsp_Click;
            // 
            // btnxoasp
            // 
            btnxoasp.Location = new Point(966, 418);
            btnxoasp.Name = "btnxoasp";
            btnxoasp.Size = new Size(112, 34);
            btnxoasp.TabIndex = 22;
            btnxoasp.Text = "Xoa";
            btnxoasp.UseVisualStyleBackColor = true;
            btnxoasp.Click += btnxoasp_Click;
            // 
            // btnsuasp
            // 
            btnsuasp.Location = new Point(966, 362);
            btnsuasp.Name = "btnsuasp";
            btnsuasp.Size = new Size(112, 34);
            btnsuasp.TabIndex = 21;
            btnsuasp.Text = "Sua";
            btnsuasp.UseVisualStyleBackColor = true;
            btnsuasp.Click += btnsuasp_Click;
            // 
            // btnthemsp
            // 
            btnthemsp.Location = new Point(966, 306);
            btnthemsp.Name = "btnthemsp";
            btnthemsp.Size = new Size(112, 34);
            btnthemsp.TabIndex = 20;
            btnthemsp.Text = "Them";
            btnthemsp.UseVisualStyleBackColor = true;
            btnthemsp.Click += btnthemsp_Click;
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(12, 6);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 24;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // btnluusp
            // 
            btnluusp.Location = new Point(966, 530);
            btnluusp.Name = "btnluusp";
            btnluusp.Size = new Size(112, 34);
            btnluusp.TabIndex = 25;
            btnluusp.Text = "Luu";
            btnluusp.UseVisualStyleBackColor = true;
            btnluusp.Click += btnluusp_Click;
            // 
            // Products
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1153, 577);
            Controls.Add(btnluusp);
            Controls.Add(btnback);
            Controls.Add(btnclearsp);
            Controls.Add(btnxoasp);
            Controls.Add(btnsuasp);
            Controls.Add(btnthemsp);
            Controls.Add(groupBox2);
            Controls.Add(lblqlncc);
            Controls.Add(groupBox1);
            Name = "Products";
            Text = "Products";
            Load += Products_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nbrtoithieusp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nbrsolgsp).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvttsp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblqlncc;
        private Label lblsoluongsp;
        private Label lblgiabansp;
        private Label lbldonvisp;
        private Label lbltensp;
        private Label lblmasp;
        private Label lblgianhapsp;
        private Label lbltoithieusp;
        private TextBox txtmasp;
        private TextBox txttensp;
        private TextBox txtgianhapsp;
        private TextBox txtgiabansp;
        private TextBox txttimkiemsp;
        private Label lbltimkiemsp;
        private GroupBox groupBox2;
        private DataGridView dgvttsp;
        private Button btnclearsp;
        private Button btnxoasp;
        private Button btnsuasp;
        private Button btnthemsp;
        private Button btnback;
        private NumericUpDown nbrsolgsp;
        private ComboBox cbbdonvisp;
        private NumericUpDown nbrtoithieusp;
        private Button btnluusp;
    }
}