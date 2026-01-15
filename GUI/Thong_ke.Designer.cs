namespace GUI
{
    partial class Thong_ke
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
            dgvthongke = new DataGridView();
            btnexcel = new Button();
            btnluuthongke = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvthongke).BeginInit();
            SuspendLayout();
            // 
            // btnback
            // 
            btnback.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(6, 6);
            btnback.Name = "btnback";
            btnback.Size = new Size(41, 52);
            btnback.TabIndex = 30;
            btnback.Text = "<";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // lblqlncc
            // 
            lblqlncc.AutoSize = true;
            lblqlncc.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblqlncc.ForeColor = Color.DeepSkyBlue;
            lblqlncc.Location = new Point(456, 9);
            lblqlncc.Name = "lblqlncc";
            lblqlncc.Size = new Size(221, 38);
            lblqlncc.TabIndex = 29;
            lblqlncc.Text = "Financial Report";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvthongke);
            groupBox1.Location = new Point(12, 106);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(878, 354);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong ke bill";
            // 
            // dgvthongke
            // 
            dgvthongke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvthongke.Location = new Point(6, 30);
            dgvthongke.Name = "dgvthongke";
            dgvthongke.RowHeadersWidth = 62;
            dgvthongke.Size = new Size(866, 318);
            dgvthongke.TabIndex = 0;
            // 
            // btnexcel
            // 
            btnexcel.Location = new Point(943, 307);
            btnexcel.Name = "btnexcel";
            btnexcel.Size = new Size(112, 34);
            btnexcel.TabIndex = 33;
            btnexcel.Text = "Xuat excel";
            btnexcel.UseVisualStyleBackColor = true;
            btnexcel.Click += btnexcel_Click;
            // 
            // btnluuthongke
            // 
            btnluuthongke.Location = new Point(943, 234);
            btnluuthongke.Name = "btnluuthongke";
            btnluuthongke.Size = new Size(112, 34);
            btnluuthongke.TabIndex = 32;
            btnluuthongke.Text = "Luu";
            btnluuthongke.UseVisualStyleBackColor = true;
            btnluuthongke.Click += btnluuthongke_Click;
            // 
            // Thong_ke
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1147, 558);
            Controls.Add(btnexcel);
            Controls.Add(btnluuthongke);
            Controls.Add(groupBox1);
            Controls.Add(btnback);
            Controls.Add(lblqlncc);
            Name = "Thong_ke";
            Text = "Thong_ke";
            Load += Thong_ke_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvthongke).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnback;
        private Label lblqlncc;
        private GroupBox groupBox1;
        private DataGridView dgvthongke;
        private Button btnexcel;
        private Button btnluuthongke;
    }
}