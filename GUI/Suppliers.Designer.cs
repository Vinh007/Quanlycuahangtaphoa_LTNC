namespace GUI
{
    partial class Suppliers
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
            lblmncc = new Label();
            lbltncc = new Label();
            lblsdtncc = new Label();
            lbldcncc = new Label();
            lblencc = new Label();
            txtmancc = new TextBox();
            txtemailncc = new TextBox();
            txtsdtncc = new TextBox();
            txtdiachincc = new TextBox();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            btnthemncc = new Button();
            txttenncc = new TextBox();
            txttimkiemncc = new TextBox();
            lbltimkiemncc = new Label();
            btnsuancc = new Button();
            btnxoancc = new Button();
            btnclearncc = new Button();
            groupBox1 = new GroupBox();
            dgvncc = new DataGridView();
            groupBox2 = new GroupBox();
            btnback = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvncc).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(375, 14);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(298, 38);
            lblqlncc.TabIndex = 1;
            lblqlncc.Text = "Supplier management";
            // 
            // lblmncc
            // 
            lblmncc.AutoSize = true;
            lblmncc.Location = new Point(32, 47);
            lblmncc.Name = "lblmncc";
            lblmncc.Size = new Size(41, 25);
            lblmncc.TabIndex = 2;
            lblmncc.Text = "Ma:";
            // 
            // lbltncc
            // 
            lbltncc.AutoSize = true;
            lbltncc.Location = new Point(347, 122);
            lbltncc.Name = "lbltncc";
            lbltncc.Size = new Size(153, 25);
            lbltncc.TabIndex = 3;
            lbltncc.Text = "Ten nha cung cap:\r\n";
            // 
            // lblsdtncc
            // 
            lblsdtncc.AutoSize = true;
            lblsdtncc.Location = new Point(379, 47);
            lblsdtncc.Name = "lblsdtncc";
            lblsdtncc.Size = new Size(121, 25);
            lblsdtncc.TabIndex = 4;
            lblsdtncc.Text = "So dien thoai:";
            // 
            // lbldcncc
            // 
            lbldcncc.AutoSize = true;
            lbldcncc.Location = new Point(785, 47);
            lbldcncc.Name = "lbldcncc";
            lbldcncc.Size = new Size(69, 25);
            lbldcncc.TabIndex = 5;
            lbldcncc.Text = "Dia chi:";
            // 
            // lblencc
            // 
            lblencc.AutoSize = true;
            lblencc.Location = new Point(14, 122);
            lblencc.Name = "lblencc";
            lblencc.Size = new Size(58, 25);
            lblencc.TabIndex = 6;
            lblencc.Text = "Email:";
            // 
            // txtmancc
            // 
            txtmancc.Location = new Point(79, 47);
            txtmancc.Name = "txtmancc";
            txtmancc.Size = new Size(233, 31);
            txtmancc.TabIndex = 7;
            // 
            // txtemailncc
            // 
            txtemailncc.Location = new Point(79, 116);
            txtemailncc.Name = "txtemailncc";
            txtemailncc.Size = new Size(233, 31);
            txtemailncc.TabIndex = 8;
            // 
            // txtsdtncc
            // 
            txtsdtncc.Location = new Point(506, 44);
            txtsdtncc.Name = "txtsdtncc";
            txtsdtncc.Size = new Size(233, 31);
            txtsdtncc.TabIndex = 9;
            // 
            // txtdiachincc
            // 
            txtdiachincc.Location = new Point(861, 44);
            txtdiachincc.Name = "txtdiachincc";
            txtdiachincc.Size = new Size(233, 31);
            txtdiachincc.TabIndex = 11;
            // 
            // btnthemncc
            // 
            btnthemncc.Location = new Point(959, 251);
            btnthemncc.Name = "btnthemncc";
            btnthemncc.Size = new Size(112, 34);
            btnthemncc.TabIndex = 13;
            btnthemncc.Text = "Them";
            btnthemncc.UseVisualStyleBackColor = true;
            btnthemncc.Click += btnthemncc_Click;
            // 
            // txttenncc
            // 
            txttenncc.Location = new Point(506, 119);
            txttenncc.Name = "txttenncc";
            txttenncc.Size = new Size(233, 31);
            txttenncc.TabIndex = 14;
            // 
            // txttimkiemncc
            // 
            txttimkiemncc.Location = new Point(861, 122);
            txttimkiemncc.Name = "txttimkiemncc";
            txttimkiemncc.Size = new Size(233, 31);
            txttimkiemncc.TabIndex = 16;
            txttimkiemncc.TextChanged += txttimkiemncc_TextChanged;
            // 
            // lbltimkiemncc
            // 
            lbltimkiemncc.AutoSize = true;
            lbltimkiemncc.Location = new Point(766, 125);
            lbltimkiemncc.Name = "lbltimkiemncc";
            lbltimkiemncc.Size = new Size(88, 25);
            lbltimkiemncc.TabIndex = 15;
            lbltimkiemncc.Text = "Tim kiem:";
            // 
            // btnsuancc
            // 
            btnsuancc.Location = new Point(959, 335);
            btnsuancc.Name = "btnsuancc";
            btnsuancc.Size = new Size(112, 34);
            btnsuancc.TabIndex = 17;
            btnsuancc.Text = "Sua";
            btnsuancc.UseVisualStyleBackColor = true;
            btnsuancc.Click += btnsuancc_Click;
            // 
            // btnxoancc
            // 
            btnxoancc.Location = new Point(959, 419);
            btnxoancc.Name = "btnxoancc";
            btnxoancc.Size = new Size(112, 34);
            btnxoancc.TabIndex = 18;
            btnxoancc.Text = "Xoa";
            btnxoancc.UseVisualStyleBackColor = true;
            btnxoancc.Click += btnxoancc_Click;
            // 
            // btnclearncc
            // 
            btnclearncc.Location = new Point(959, 503);
            btnclearncc.Name = "btnclearncc";
            btnclearncc.Size = new Size(112, 34);
            btnclearncc.TabIndex = 19;
            btnclearncc.Text = "Clear";
            btnclearncc.UseVisualStyleBackColor = true;
            btnclearncc.Click += btnclearncc_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvncc);
            groupBox1.Location = new Point(16, 239);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(890, 298);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sach nha cung cap";
            // 
            // dgvncc
            // 
            dgvncc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvncc.Location = new Point(6, 30);
            dgvncc.Name = "dgvncc";
            dgvncc.RowHeadersWidth = 62;
            dgvncc.Size = new Size(878, 262);
            dgvncc.TabIndex = 0;
            dgvncc.CellContentClick += dgvncc_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtsdtncc);
            groupBox2.Controls.Add(lblmncc);
            groupBox2.Controls.Add(lbltncc);
            groupBox2.Controls.Add(lblsdtncc);
            groupBox2.Controls.Add(lbldcncc);
            groupBox2.Controls.Add(txttimkiemncc);
            groupBox2.Controls.Add(lblencc);
            groupBox2.Controls.Add(lbltimkiemncc);
            groupBox2.Controls.Add(txtmancc);
            groupBox2.Controls.Add(txttenncc);
            groupBox2.Controls.Add(txtemailncc);
            groupBox2.Controls.Add(txtdiachincc);
            groupBox2.Location = new Point(16, 70);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1103, 163);
            groupBox2.TabIndex = 21;
            groupBox2.TabStop = false;
            groupBox2.Text = "Nhap thong tin nha cung cap";
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(16, 10);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 22;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // Suppliers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 553);
            Controls.Add(btnback);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnclearncc);
            Controls.Add(btnxoancc);
            Controls.Add(btnsuancc);
            Controls.Add(btnthemncc);
            Controls.Add(lblqlncc);
            Name = "Suppliers";
            Text = "Suppliers";
            Load += Suppliers_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvncc).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblqlncc;
        private Label lblmncc;
        private Label lbltncc;
        private Label lblsdtncc;
        private Label lbldcncc;
        private Label lblencc;
        private TextBox txtmancc;
        private TextBox txtemailncc;
        private TextBox txtsdtncc;
        private TextBox txtdiachincc;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Button btnthemncc;
        private TextBox txttenncc;
        private TextBox txttimkiemncc;
        private Label lbltimkiemncc;
        private Button btnsuancc;
        private Button btnxoancc;
        private Button btnclearncc;
        private GroupBox groupBox1;
        private DataGridView dgvncc;
        private GroupBox groupBox2;
        private Button btnback;
    }
}