namespace GUI
{
    partial class inventory_management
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
            txtdvtt = new TextBox();
            nbrtoithieutt = new NumericUpDown();
            cbbmatt = new ComboBox();
            nbrsolgkhott = new NumericUpDown();
            txttimkiemtt = new TextBox();
            lbltimkiemtt = new Label();
            txtgbtt = new TextBox();
            txttsptt = new TextBox();
            lbltoithieutt = new Label();
            lblsolgkhott = new Label();
            lbltsptt = new Label();
            lblgbtt = new Label();
            lbldvtt = new Label();
            lblmatt = new Label();
            btnclearsp = new Button();
            groupBox2 = new GroupBox();
            dgvtt = new DataGridView();
            btnback = new Button();
            txtcanhbao = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nbrtoithieutt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nbrsolgkhott).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvtt).BeginInit();
            SuspendLayout();
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(422, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(315, 38);
            lblqlncc.TabIndex = 3;
            lblqlncc.Text = "Inventory management";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtdvtt);
            groupBox1.Controls.Add(nbrtoithieutt);
            groupBox1.Controls.Add(cbbmatt);
            groupBox1.Controls.Add(nbrsolgkhott);
            groupBox1.Controls.Add(txttimkiemtt);
            groupBox1.Controls.Add(lbltimkiemtt);
            groupBox1.Controls.Add(txtgbtt);
            groupBox1.Controls.Add(txttsptt);
            groupBox1.Controls.Add(lbltoithieutt);
            groupBox1.Controls.Add(lblsolgkhott);
            groupBox1.Controls.Add(lbltsptt);
            groupBox1.Controls.Add(lblgbtt);
            groupBox1.Controls.Add(lbldvtt);
            groupBox1.Controls.Add(lblmatt);
            groupBox1.Location = new Point(12, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1116, 196);
            groupBox1.TabIndex = 34;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong tin kho hang";
            // 
            // txtdvtt
            // 
            txtdvtt.Location = new Point(334, 55);
            txtdvtt.Name = "txtdvtt";
            txtdvtt.ReadOnly = true;
            txtdvtt.Size = new Size(176, 31);
            txtdvtt.TabIndex = 18;
            // 
            // nbrtoithieutt
            // 
            nbrtoithieutt.Location = new Point(932, 52);
            nbrtoithieutt.Name = "nbrtoithieutt";
            nbrtoithieutt.ReadOnly = true;
            nbrtoithieutt.Size = new Size(176, 31);
            nbrtoithieutt.TabIndex = 17;
            // 
            // cbbmatt
            // 
            cbbmatt.FormattingEnabled = true;
            cbbmatt.Location = new Point(53, 55);
            cbbmatt.Name = "cbbmatt";
            cbbmatt.Size = new Size(157, 33);
            cbbmatt.TabIndex = 16;
            cbbmatt.SelectedIndexChanged += cbbmatt_SelectedIndexChanged;
            // 
            // nbrsolgkhott
            // 
            nbrsolgkhott.Location = new Point(167, 136);
            nbrsolgkhott.Name = "nbrsolgkhott";
            nbrsolgkhott.ReadOnly = true;
            nbrsolgkhott.Size = new Size(170, 31);
            nbrsolgkhott.TabIndex = 15;
            // 
            // txttimkiemtt
            // 
            txttimkiemtt.Location = new Point(932, 136);
            txttimkiemtt.Name = "txttimkiemtt";
            txttimkiemtt.Size = new Size(176, 31);
            txttimkiemtt.TabIndex = 14;
            txttimkiemtt.TextChanged += txttimkiemtt_TextChanged;
            // 
            // lbltimkiemtt
            // 
            lbltimkiemtt.AutoSize = true;
            lbltimkiemtt.Location = new Point(838, 139);
            lbltimkiemtt.Name = "lbltimkiemtt";
            lbltimkiemtt.Size = new Size(88, 25);
            lbltimkiemtt.TabIndex = 13;
            lbltimkiemtt.Text = "Tim kiem:";
            // 
            // txtgbtt
            // 
            txtgbtt.Location = new Point(627, 52);
            txtgbtt.Name = "txtgbtt";
            txtgbtt.ReadOnly = true;
            txtgbtt.Size = new Size(176, 31);
            txtgbtt.TabIndex = 10;
            // 
            // txttsptt
            // 
            txttsptt.Location = new Point(573, 136);
            txttsptt.Name = "txttsptt";
            txttsptt.ReadOnly = true;
            txttsptt.Size = new Size(230, 31);
            txttsptt.TabIndex = 8;
            // 
            // lbltoithieutt
            // 
            lbltoithieutt.AutoSize = true;
            lbltoithieutt.Location = new Point(844, 55);
            lbltoithieutt.Name = "lbltoithieutt";
            lbltoithieutt.Size = new Size(82, 25);
            lbltoithieutt.TabIndex = 3;
            lbltoithieutt.Text = "Toi thieu:";
            // 
            // lblsolgkhott
            // 
            lblsolgkhott.AutoSize = true;
            lblsolgkhott.Location = new Point(6, 139);
            lblsolgkhott.Name = "lblsolgkhott";
            lblsolgkhott.Size = new Size(155, 25);
            lblsolgkhott.TabIndex = 6;
            lblsolgkhott.Text = "So luong ton kho:";
            // 
            // lbltsptt
            // 
            lbltsptt.AutoSize = true;
            lbltsptt.Location = new Point(446, 139);
            lbltsptt.Name = "lbltsptt";
            lbltsptt.Size = new Size(125, 25);
            lbltsptt.TabIndex = 1;
            lbltsptt.Text = "Ten san pham:";
            // 
            // lblgbtt
            // 
            lblgbtt.AutoSize = true;
            lblgbtt.Location = new Point(545, 58);
            lblgbtt.Name = "lblgbtt";
            lblgbtt.Size = new Size(76, 25);
            lblgbtt.TabIndex = 4;
            lblgbtt.Text = "Gia ban:";
            // 
            // lbldvtt
            // 
            lbldvtt.AutoSize = true;
            lbldvtt.Location = new Point(255, 58);
            lbldvtt.Name = "lbldvtt";
            lbldvtt.Size = new Size(73, 25);
            lbldvtt.TabIndex = 3;
            lbldvtt.Text = "Don vi: ";
            // 
            // lblmatt
            // 
            lblmatt.AutoSize = true;
            lblmatt.Location = new Point(6, 58);
            lblmatt.Name = "lblmatt";
            lblmatt.Size = new Size(41, 25);
            lblmatt.TabIndex = 0;
            lblmatt.Text = "Ma:";
            // 
            // btnclearsp
            // 
            btnclearsp.Location = new Point(957, 520);
            btnclearsp.Name = "btnclearsp";
            btnclearsp.Size = new Size(112, 34);
            btnclearsp.TabIndex = 39;
            btnclearsp.Text = "Clear";
            btnclearsp.UseVisualStyleBackColor = true;
            btnclearsp.Click += btnclearsp_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvtt);
            groupBox2.Location = new Point(12, 287);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(888, 273);
            groupBox2.TabIndex = 35;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach san pham";
            // 
            // dgvtt
            // 
            dgvtt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvtt.Location = new Point(6, 30);
            dgvtt.Name = "dgvtt";
            dgvtt.RowHeadersWidth = 62;
            dgvtt.Size = new Size(876, 237);
            dgvtt.TabIndex = 0;
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(12, 5);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 40;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // txtcanhbao
            // 
            txtcanhbao.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtcanhbao.Location = new Point(906, 335);
            txtcanhbao.Name = "txtcanhbao";
            txtcanhbao.ReadOnly = true;
            txtcanhbao.Size = new Size(222, 29);
            txtcanhbao.TabIndex = 19;
            txtcanhbao.TextChanged += txtcanhbao_TextChanged;
            // 
            // inventory_management
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 579);
            Controls.Add(txtcanhbao);
            Controls.Add(btnback);
            Controls.Add(btnclearsp);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblqlncc);
            Name = "inventory_management";
            Text = "inventory_management";
            Load += inventory_management_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nbrtoithieutt).EndInit();
            ((System.ComponentModel.ISupportInitialize)nbrsolgkhott).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvtt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblqlncc;
        private GroupBox groupBox1;
        private NumericUpDown nbrtoithieutt;
        private NumericUpDown nbrsolgkhott;
        private TextBox txttimkiemtt;
        private Label lbltimkiemtt;
        private TextBox txtgbtt;
        private TextBox txttsptt;
        private Label lbltoithieutt;
        private Label lblsolgkhott;
        private Label lblgbtt;
        private Label lbldvtt;
        private Label lbltsptt;
        private Label lblmatt;
        private Button btnclearsp;
        private GroupBox groupBox2;
        private DataGridView dgvtt;
        private Button btnback;
        private ComboBox cbbmatt;
        private TextBox txtdvtt;
        private TextBox txtcanhbao;
    }
}