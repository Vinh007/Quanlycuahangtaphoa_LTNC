namespace GUI
{
    partial class Sales_Invoice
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
            txtdonvihdbh = new TextBox();
            lbldonvihdbh = new Label();
            txtsdthdbh = new TextBox();
            dthdbh = new DateTimePicker();
            lblngayhdbh = new Label();
            txtthanhtienhdbh = new TextBox();
            txttimkiemhdbh = new TextBox();
            lbltimkiemhdbh = new Label();
            lblthanhtienhdbh = new Label();
            cbbmasphdbh = new ComboBox();
            txttensphdbh = new TextBox();
            lbltensphdbh = new Label();
            lblmasphdbh = new Label();
            nbrsolghdbh = new NumericUpDown();
            lblsolghdbh = new Label();
            lblsdthdbh = new Label();
            cbbmakhhdbh = new ComboBox();
            lbldcnhdbh = new Label();
            txttenkhhdbh = new TextBox();
            txtdcnhdbh = new TextBox();
            txtgbhdbh = new TextBox();
            lblgbhdbh = new Label();
            lblmakhhdbh = new Label();
            lbltenkhhdbn = new Label();
            txtmabill = new TextBox();
            lblmabill = new Label();
            btnclearhdbh = new Button();
            btnxoahdbh = new Button();
            btnsuahdbh = new Button();
            btnthemhdbh = new Button();
            groupBox2 = new GroupBox();
            dgvhdbh = new DataGridView();
            btnluuhdbh = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nbrsolghdbh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvhdbh).BeginInit();
            SuspendLayout();
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(11, 6);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 28;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(461, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(179, 38);
            lblqlncc.TabIndex = 27;
            lblqlncc.Text = "Sales Invoice";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtdonvihdbh);
            groupBox1.Controls.Add(lbldonvihdbh);
            groupBox1.Controls.Add(txtsdthdbh);
            groupBox1.Controls.Add(dthdbh);
            groupBox1.Controls.Add(lblngayhdbh);
            groupBox1.Controls.Add(txtthanhtienhdbh);
            groupBox1.Controls.Add(txttimkiemhdbh);
            groupBox1.Controls.Add(lbltimkiemhdbh);
            groupBox1.Controls.Add(lblthanhtienhdbh);
            groupBox1.Controls.Add(cbbmasphdbh);
            groupBox1.Controls.Add(txttensphdbh);
            groupBox1.Controls.Add(lbltensphdbh);
            groupBox1.Controls.Add(lblmasphdbh);
            groupBox1.Controls.Add(nbrsolghdbh);
            groupBox1.Controls.Add(lblsolghdbh);
            groupBox1.Controls.Add(lblsdthdbh);
            groupBox1.Controls.Add(cbbmakhhdbh);
            groupBox1.Controls.Add(lbldcnhdbh);
            groupBox1.Controls.Add(txttenkhhdbh);
            groupBox1.Controls.Add(txtdcnhdbh);
            groupBox1.Controls.Add(txtgbhdbh);
            groupBox1.Controls.Add(lblgbhdbh);
            groupBox1.Controls.Add(lblmakhhdbh);
            groupBox1.Controls.Add(lbltenkhhdbn);
            groupBox1.Controls.Add(txtmabill);
            groupBox1.Controls.Add(lblmabill);
            groupBox1.Location = new Point(12, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1113, 627);
            groupBox1.TabIndex = 29;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hoa don ban hang";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtdonvihdbh
            // 
            txtdonvihdbh.Location = new Point(97, 510);
            txtdonvihdbh.Name = "txtdonvihdbh";
            txtdonvihdbh.ReadOnly = true;
            txtdonvihdbh.Size = new Size(344, 31);
            txtdonvihdbh.TabIndex = 45;
            // 
            // lbldonvihdbh
            // 
            lbldonvihdbh.AutoSize = true;
            lbldonvihdbh.Location = new Point(9, 513);
            lbldonvihdbh.Name = "lbldonvihdbh";
            lbldonvihdbh.Size = new Size(73, 25);
            lbldonvihdbh.TabIndex = 44;
            lbldonvihdbh.Text = "Don vi: ";
            // 
            // txtsdthdbh
            // 
            txtsdthdbh.Location = new Point(67, 326);
            txtsdthdbh.Name = "txtsdthdbh";
            txtsdthdbh.ReadOnly = true;
            txtsdthdbh.Size = new Size(374, 31);
            txtsdthdbh.TabIndex = 43;
            // 
            // dthdbh
            // 
            dthdbh.Format = DateTimePickerFormat.Short;
            dthdbh.Location = new Point(179, 578);
            dthdbh.Name = "dthdbh";
            dthdbh.Size = new Size(262, 31);
            dthdbh.TabIndex = 29;
            // 
            // lblngayhdbh
            // 
            lblngayhdbh.AutoSize = true;
            lblngayhdbh.Location = new Point(9, 581);
            lblngayhdbh.Name = "lblngayhdbh";
            lblngayhdbh.Size = new Size(164, 25);
            lblngayhdbh.TabIndex = 40;
            lblngayhdbh.Text = "Ngay lap hoa don :";
            // 
            // txtthanhtienhdbh
            // 
            txtthanhtienhdbh.Location = new Point(771, 418);
            txtthanhtienhdbh.Name = "txtthanhtienhdbh";
            txtthanhtienhdbh.ReadOnly = true;
            txtthanhtienhdbh.Size = new Size(336, 31);
            txtthanhtienhdbh.TabIndex = 42;
            // 
            // txttimkiemhdbh
            // 
            txttimkiemhdbh.Location = new Point(761, 510);
            txttimkiemhdbh.Name = "txttimkiemhdbh";
            txttimkiemhdbh.Size = new Size(346, 31);
            txttimkiemhdbh.TabIndex = 30;
            txttimkiemhdbh.TextChanged += txttimkiemhdbh_TextChanged;
            // 
            // lbltimkiemhdbh
            // 
            lbltimkiemhdbh.AutoSize = true;
            lbltimkiemhdbh.Location = new Point(667, 513);
            lbltimkiemhdbh.Name = "lbltimkiemhdbh";
            lbltimkiemhdbh.Size = new Size(88, 25);
            lbltimkiemhdbh.TabIndex = 29;
            lbltimkiemhdbh.Text = "Tim kiem:";
            // 
            // lblthanhtienhdbh
            // 
            lblthanhtienhdbh.AutoSize = true;
            lblthanhtienhdbh.Location = new Point(667, 420);
            lblthanhtienhdbh.Name = "lblthanhtienhdbh";
            lblthanhtienhdbh.Size = new Size(98, 25);
            lblthanhtienhdbh.TabIndex = 41;
            lblthanhtienhdbh.Text = "Thanh tien:";
            // 
            // cbbmasphdbh
            // 
            cbbmasphdbh.FormattingEnabled = true;
            cbbmasphdbh.Location = new Point(797, 48);
            cbbmasphdbh.Name = "cbbmasphdbh";
            cbbmasphdbh.Size = new Size(310, 33);
            cbbmasphdbh.TabIndex = 39;
            cbbmasphdbh.SelectedIndexChanged += cbbmasphdbh_SelectedIndexChanged;
            // 
            // txttensphdbh
            // 
            txttensphdbh.Location = new Point(798, 142);
            txttensphdbh.Name = "txttensphdbh";
            txttensphdbh.ReadOnly = true;
            txttensphdbh.Size = new Size(309, 31);
            txttensphdbh.TabIndex = 37;
            // 
            // lbltensphdbh
            // 
            lbltensphdbh.AutoSize = true;
            lbltensphdbh.Location = new Point(667, 141);
            lbltensphdbh.Name = "lbltensphdbh";
            lbltensphdbh.Size = new Size(125, 25);
            lbltensphdbh.TabIndex = 36;
            lbltensphdbh.Text = "Ten san pham:";
            // 
            // lblmasphdbh
            // 
            lblmasphdbh.AutoSize = true;
            lblmasphdbh.Location = new Point(667, 48);
            lblmasphdbh.Name = "lblmasphdbh";
            lblmasphdbh.Size = new Size(124, 25);
            lblmasphdbh.TabIndex = 20;
            lblmasphdbh.Text = "Ma san pham:";
            // 
            // nbrsolghdbh
            // 
            nbrsolghdbh.Location = new Point(761, 326);
            nbrsolghdbh.Name = "nbrsolghdbh";
            nbrsolghdbh.Size = new Size(346, 31);
            nbrsolghdbh.TabIndex = 31;
            nbrsolghdbh.ValueChanged += nbrsolghdbh_ValueChanged;
            // 
            // lblsolghdbh
            // 
            lblsolghdbh.AutoSize = true;
            lblsolghdbh.Location = new Point(667, 327);
            lblsolghdbh.Name = "lblsolghdbh";
            lblsolghdbh.Size = new Size(88, 25);
            lblsolghdbh.TabIndex = 23;
            lblsolghdbh.Text = "So luong:";
            // 
            // lblsdthdbh
            // 
            lblsdthdbh.AutoSize = true;
            lblsdthdbh.Location = new Point(9, 327);
            lblsdthdbh.Name = "lblsdthdbh";
            lblsdthdbh.Size = new Size(52, 25);
            lblsdthdbh.TabIndex = 21;
            lblsdthdbh.Text = "SDT: ";
            // 
            // cbbmakhhdbh
            // 
            cbbmakhhdbh.FormattingEnabled = true;
            cbbmakhhdbh.Location = new Point(80, 140);
            cbbmakhhdbh.Name = "cbbmakhhdbh";
            cbbmakhhdbh.Size = new Size(361, 33);
            cbbmakhhdbh.TabIndex = 33;
            cbbmakhhdbh.SelectedIndexChanged += cbbmakhhdbh_SelectedIndexChanged;
            // 
            // lbldcnhdbh
            // 
            lbldcnhdbh.AutoSize = true;
            lbldcnhdbh.Location = new Point(9, 420);
            lbldcnhdbh.Name = "lbldcnhdbh";
            lbldcnhdbh.Size = new Size(113, 25);
            lbldcnhdbh.TabIndex = 18;
            lbldcnhdbh.Text = "Dia chi nhan:";
            // 
            // txttenkhhdbh
            // 
            txttenkhhdbh.Location = new Point(80, 234);
            txttenkhhdbh.Name = "txttenkhhdbh";
            txttenkhhdbh.ReadOnly = true;
            txttenkhhdbh.Size = new Size(361, 31);
            txttenkhhdbh.TabIndex = 34;
            // 
            // txtdcnhdbh
            // 
            txtdcnhdbh.Location = new Point(127, 418);
            txtdcnhdbh.Name = "txtdcnhdbh";
            txtdcnhdbh.ReadOnly = true;
            txtdcnhdbh.Size = new Size(314, 31);
            txtdcnhdbh.TabIndex = 27;
            // 
            // txtgbhdbh
            // 
            txtgbhdbh.Location = new Point(749, 234);
            txtgbhdbh.Name = "txtgbhdbh";
            txtgbhdbh.ReadOnly = true;
            txtgbhdbh.Size = new Size(358, 31);
            txtgbhdbh.TabIndex = 28;
            // 
            // lblgbhdbh
            // 
            lblgbhdbh.AutoSize = true;
            lblgbhdbh.Location = new Point(667, 234);
            lblgbhdbh.Name = "lblgbhdbh";
            lblgbhdbh.Size = new Size(76, 25);
            lblgbhdbh.TabIndex = 22;
            lblgbhdbh.Text = "Gia ban:";
            // 
            // lblmakhhdbh
            // 
            lblmakhhdbh.AutoSize = true;
            lblmakhhdbh.Location = new Point(9, 141);
            lblmakhhdbh.Name = "lblmakhhdbh";
            lblmakhhdbh.Size = new Size(69, 25);
            lblmakhhdbh.TabIndex = 33;
            lblmakhhdbh.Text = "Ma KH:";
            // 
            // lbltenkhhdbn
            // 
            lbltenkhhdbn.AutoSize = true;
            lbltenkhhdbn.Location = new Point(9, 234);
            lbltenkhhdbn.Name = "lbltenkhhdbn";
            lbltenkhhdbn.Size = new Size(70, 25);
            lbltenkhhdbn.TabIndex = 17;
            lbltenkhhdbn.Text = "Ten KH:";
            // 
            // txtmabill
            // 
            txtmabill.Location = new Point(80, 48);
            txtmabill.Name = "txtmabill";
            txtmabill.Size = new Size(361, 31);
            txtmabill.TabIndex = 19;
            // 
            // lblmabill
            // 
            lblmabill.AutoSize = true;
            lblmabill.Location = new Point(9, 48);
            lblmabill.Name = "lblmabill";
            lblmabill.Size = new Size(69, 25);
            lblmabill.TabIndex = 16;
            lblmabill.Text = "Ma bill:";
            // 
            // btnclearhdbh
            // 
            btnclearhdbh.Location = new Point(1015, 841);
            btnclearhdbh.Name = "btnclearhdbh";
            btnclearhdbh.Size = new Size(112, 34);
            btnclearhdbh.TabIndex = 34;
            btnclearhdbh.Text = "Clear";
            btnclearhdbh.UseVisualStyleBackColor = true;
            btnclearhdbh.Click += btnclearhdbh_Click;
            // 
            // btnxoahdbh
            // 
            btnxoahdbh.Location = new Point(1015, 771);
            btnxoahdbh.Name = "btnxoahdbh";
            btnxoahdbh.Size = new Size(112, 34);
            btnxoahdbh.TabIndex = 33;
            btnxoahdbh.Text = "Xoa";
            btnxoahdbh.UseVisualStyleBackColor = true;
            btnxoahdbh.Click += btnxoahdbh_Click;
            // 
            // btnsuahdbh
            // 
            btnsuahdbh.Location = new Point(897, 841);
            btnsuahdbh.Name = "btnsuahdbh";
            btnsuahdbh.Size = new Size(112, 34);
            btnsuahdbh.TabIndex = 32;
            btnsuahdbh.Text = "Sua";
            btnsuahdbh.UseVisualStyleBackColor = true;
            btnsuahdbh.Click += btnsuahdbh_Click;
            // 
            // btnthemhdbh
            // 
            btnthemhdbh.Location = new Point(897, 771);
            btnthemhdbh.Name = "btnthemhdbh";
            btnthemhdbh.Size = new Size(112, 34);
            btnthemhdbh.TabIndex = 31;
            btnthemhdbh.Text = "Them";
            btnthemhdbh.UseVisualStyleBackColor = true;
            btnthemhdbh.Click += btnthemhdbh_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvhdbh);
            groupBox2.Location = new Point(9, 731);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(888, 232);
            groupBox2.TabIndex = 30;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sach hoa don ban hang";
            // 
            // dgvhdbh
            // 
            dgvhdbh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvhdbh.Location = new Point(6, 30);
            dgvhdbh.Name = "dgvhdbh";
            dgvhdbh.RowHeadersWidth = 62;
            dgvhdbh.Size = new Size(876, 196);
            dgvhdbh.TabIndex = 0;
            dgvhdbh.CellContentClick += dgvhdbh_CellContentClick;
            // 
            // btnluuhdbh
            // 
            btnluuhdbh.Location = new Point(955, 915);
            btnluuhdbh.Name = "btnluuhdbh";
            btnluuhdbh.Size = new Size(112, 34);
            btnluuhdbh.TabIndex = 35;
            btnluuhdbh.Text = "Luu";
            btnluuhdbh.UseVisualStyleBackColor = true;
            btnluuhdbh.Click += btnluuhdbh_Click;
            // 
            // Sales_Invoice
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1137, 1050);
            Controls.Add(btnluuhdbh);
            Controls.Add(btnclearhdbh);
            Controls.Add(btnxoahdbh);
            Controls.Add(btnsuahdbh);
            Controls.Add(btnthemhdbh);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnback);
            Controls.Add(lblqlncc);
            Name = "Sales_Invoice";
            Text = "Sales_Invoice";
            Load += Sales_Invoice_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nbrsolghdbh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvhdbh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnback;
        private Label lblqlncc;
        private GroupBox groupBox1;
        private DateTimePicker dthdbh;
        private Label lblngayhdbh;
        private ComboBox cbbmasphdbh;
        private NumericUpDown nbrsolghdbh;
        private Label lblsolghdbh;
        private TextBox txttensphdbh;
        private Label lbltensphdbh;
        private TextBox txtdcnhdbh;
        private Label lbldcnhdbh;
        private TextBox txttenkhhdbh;
        private Label lblmasphdbh;
        private TextBox txtgbhdbh;
        private Label lblgbhdbh;
        private Label lblmakhhdbh;
        private TextBox txttimkiemhdbh;
        private Label lbltenkhhdbn;
        private Label lbltimkiemhdbh;
        private TextBox txtmabill;
        private Label lblsdthdbh;
        private Label lblmabill;
        private ComboBox cbbmakhhdbh;
        private TextBox txtthanhtienhdbh;
        private Label lblthanhtienhdbh;
        private Button btnclearhdbh;
        private Button btnxoahdbh;
        private Button btnsuahdbh;
        private Button btnthemhdbh;
        private GroupBox groupBox2;
        private DataGridView dgvhdbh;
        private TextBox txtsdthdbh;
        private Button btnluuhdbh;
        private TextBox txtdonvihdbh;
        private Label lbldonvihdbh;
    }
}