namespace GUI
{
    partial class Customers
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
            lblqlncc = new Label();
            groupBox1 = new GroupBox();
            txtsdtkh = new TextBox();
            lblsdtkh = new Label();
            lblmkh = new Label();
            txtdckh = new TextBox();
            txttenkh = new TextBox();
            lbldckh = new Label();
            txtmakh = new TextBox();
            txttimkiemkh = new TextBox();
            lbltimkiemkh = new Label();
            lbltenkh = new Label();
            groupBox2 = new GroupBox();
            dgvttkh = new DataGridView();
            btnclearkh = new Button();
            btnxoakh = new Button();
            btnsuakh = new Button();
            btnthemkh = new Button();
            btnback = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvttkh).BeginInit();
            SuspendLayout();
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(426, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(316, 38);
            lblqlncc.TabIndex = 2;
            lblqlncc.Text = "Customer management";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtsdtkh);
            groupBox1.Controls.Add(lblsdtkh);
            groupBox1.Controls.Add(lblmkh);
            groupBox1.Controls.Add(txtdckh);
            groupBox1.Controls.Add(txttenkh);
            groupBox1.Controls.Add(lbldckh);
            groupBox1.Controls.Add(txtmakh);
            groupBox1.Controls.Add(txttimkiemkh);
            groupBox1.Controls.Add(lbltimkiemkh);
            groupBox1.Controls.Add(lbltenkh);
            groupBox1.Location = new Point(12, 85);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1124, 170);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhap thong tin khach hang";
            // 
            // txtsdtkh
            // 
            txtsdtkh.Location = new Point(513, 37);
            txtsdtkh.Name = "txtsdtkh";
            txtsdtkh.Size = new Size(233, 31);
            txtsdtkh.TabIndex = 24;
            // 
            // lblsdtkh
            // 
            lblsdtkh.AutoSize = true;
            lblsdtkh.Location = new Point(386, 40);
            lblsdtkh.Name = "lblsdtkh";
            lblsdtkh.Size = new Size(121, 25);
            lblsdtkh.TabIndex = 19;
            lblsdtkh.Text = "So dien thoai:";
            // 
            // lblmkh
            // 
            lblmkh.AutoSize = true;
            lblmkh.Location = new Point(39, 40);
            lblmkh.Name = "lblmkh";
            lblmkh.Size = new Size(41, 25);
            lblmkh.TabIndex = 17;
            lblmkh.Text = "Ma:";
            // 
            // txtdckh
            // 
            txtdckh.Location = new Point(513, 118);
            txtdckh.Name = "txtdckh";
            txtdckh.Size = new Size(233, 31);
            txtdckh.TabIndex = 25;
            // 
            // txttenkh
            // 
            txttenkh.Location = new Point(86, 109);
            txttenkh.Name = "txttenkh";
            txttenkh.Size = new Size(233, 31);
            txttenkh.TabIndex = 23;
            // 
            // lbldckh
            // 
            lbldckh.AutoSize = true;
            lbldckh.Location = new Point(437, 121);
            lbldckh.Name = "lbldckh";
            lbldckh.Size = new Size(69, 25);
            lbldckh.TabIndex = 20;
            lbldckh.Text = "Dia chi:";
            // 
            // txtmakh
            // 
            txtmakh.Location = new Point(86, 40);
            txtmakh.Name = "txtmakh";
            txtmakh.Size = new Size(233, 31);
            txtmakh.TabIndex = 22;
            // 
            // txttimkiemkh
            // 
            txttimkiemkh.Location = new Point(866, 40);
            txttimkiemkh.Name = "txttimkiemkh";
            txttimkiemkh.Size = new Size(233, 31);
            txttimkiemkh.TabIndex = 28;
            txttimkiemkh.TextChanged += txttimkiemkh_TextChanged;
            // 
            // lbltimkiemkh
            // 
            lbltimkiemkh.AutoSize = true;
            lbltimkiemkh.Location = new Point(771, 43);
            lbltimkiemkh.Name = "lbltimkiemkh";
            lbltimkiemkh.Size = new Size(88, 25);
            lbltimkiemkh.TabIndex = 27;
            lbltimkiemkh.Text = "Tim kiem:";
            // 
            // lbltenkh
            // 
            lbltenkh.AutoSize = true;
            lbltenkh.Location = new Point(38, 115);
            lbltenkh.Name = "lbltenkh";
            lbltenkh.Size = new Size(42, 25);
            lbltenkh.TabIndex = 21;
            lbltenkh.Text = "Ten:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvttkh);
            groupBox2.Location = new Point(12, 286);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(808, 271);
            groupBox2.TabIndex = 29;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach khach hang";
            // 
            // dgvttkh
            // 
            dgvttkh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvttkh.Location = new Point(6, 30);
            dgvttkh.Name = "dgvttkh";
            dgvttkh.RowHeadersWidth = 62;
            dgvttkh.Size = new Size(796, 234);
            dgvttkh.TabIndex = 0;
            dgvttkh.CellContentClick += dgvttkh_CellContentClick;
            // 
            // btnclearkh
            // 
            btnclearkh.Location = new Point(1024, 469);
            btnclearkh.Name = "btnclearkh";
            btnclearkh.Size = new Size(112, 34);
            btnclearkh.TabIndex = 33;
            btnclearkh.Text = "Clear";
            btnclearkh.UseVisualStyleBackColor = true;
            btnclearkh.Click += btnclearkh_Click;
            // 
            // btnxoakh
            // 
            btnxoakh.Location = new Point(852, 469);
            btnxoakh.Name = "btnxoakh";
            btnxoakh.Size = new Size(112, 34);
            btnxoakh.TabIndex = 32;
            btnxoakh.Text = "Xoa";
            btnxoakh.UseVisualStyleBackColor = true;
            btnxoakh.Click += btnxoakh_Click;
            // 
            // btnsuakh
            // 
            btnsuakh.Location = new Point(1024, 359);
            btnsuakh.Name = "btnsuakh";
            btnsuakh.Size = new Size(112, 34);
            btnsuakh.TabIndex = 31;
            btnsuakh.Text = "Sua";
            btnsuakh.UseVisualStyleBackColor = true;
            btnsuakh.Click += btnsuakh_Click;
            // 
            // btnthemkh
            // 
            btnthemkh.Location = new Point(852, 359);
            btnthemkh.Name = "btnthemkh";
            btnthemkh.Size = new Size(112, 34);
            btnthemkh.TabIndex = 30;
            btnthemkh.Text = "Them";
            btnthemkh.UseVisualStyleBackColor = true;
            btnthemkh.Click += btnthemkh_Click;
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(12, 12);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 34;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // Customers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 569);
            Controls.Add(btnback);
            Controls.Add(btnclearkh);
            Controls.Add(btnxoakh);
            Controls.Add(btnsuakh);
            Controls.Add(btnthemkh);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblqlncc);
            Name = "Customers";
            Text = "Customers";
            Load += Customers_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvttkh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblqlncc;
        private GroupBox groupBox1;
        private TextBox txtsdtkh;
        private Label lblsdtkh;
        private Label lblmkh;
        private TextBox txtdckh;
        private TextBox txttenkh;
        private Label lbldckh;
        private TextBox txtmakh;
        private TextBox txttimkiemkh;
        private Label lbltimkiemkh;
        private Label lbltenkh;
        private GroupBox groupBox2;
        private DataGridView dgvttkh;
        private Button btnclearkh;
        private Button btnxoakh;
        private Button btnsuakh;
        private Button btnthemkh;
        private Button btnback;
    }
}