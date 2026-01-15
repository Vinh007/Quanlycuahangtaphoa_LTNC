using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using Entity;

namespace GUI
{
    public partial class Suppliers : Form
    {
        private NhaCungCapBLL _bll = new NhaCungCapBLL();
        // List lưu tạm trên RAM để tìm kiếm
        private List<NhaCungCap> _listNCC = new List<NhaCungCap>();
        public Suppliers()
        {
            InitializeComponent();
            ConfigGridView();
        }

        private void ConfigGridView()
        {
            dgvncc.AutoGenerateColumns = false;
            dgvncc.Columns.Clear();

            // Đảm bảo DataPropertyName trùng khớp với Class Entity NhaCungCap
            dgvncc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã NCC", DataPropertyName = "MaNCC" });
            dgvncc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Nhà Cung Cấp", DataPropertyName = "TenNCC", Width = 200 });
            dgvncc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SĐT", DataPropertyName = "SDT" });
            dgvncc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 150 });
            dgvncc.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Địa Chỉ", DataPropertyName = "DiaChi", Width = 200 });
        }
        private void Suppliers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _listNCC = _bll.GetNhaCungCaps();
                dgvncc.DataSource = _listNCC;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnthemncc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmancc.Text))
            {MessageBox.Show("Vui lòng nhập Mã nhà cung cấp!"); txtmancc.Focus(); return;}
            if (string.IsNullOrEmpty(txttenncc.Text)) { MessageBox.Show("Vui lòng nhập Tên nhà cung cấp!"); txttenncc.Focus(); return; }
            if(string.IsNullOrEmpty(txtsdtncc.Text)) { MessageBox.Show("Vui lòng nhập SĐT nhà cung cấp!"); txtsdtncc.Focus(); return; }
            if (string.IsNullOrEmpty(txtemailncc.Text)) { MessageBox.Show("Vui lòng nhập Email nhà cung cấp!"); txtemailncc.Focus(); return; }
            if (string.IsNullOrEmpty(txtdiachincc.Text)) { MessageBox.Show("Vui lòng nhập địa chỉ nhà cung cấp!"); txtdiachincc.Focus(); return; }

            NhaCungCap ncc = new NhaCungCap()
            {
                MaNCC = txtmancc.Text,
                TenNCC = txttenncc.Text,
                SDT = txtsdtncc.Text,
                Email = txtemailncc.Text,
                DiaChi = txtdiachincc.Text
            };

            string ketqua = _bll.ThemNhaCungCap(ncc);
            MessageBox.Show(ketqua);

            if (ketqua.Contains("thành công"))
            {
                LoadData();
                btnclearncc_Click(this, EventArgs.Empty); // Clear form
            }
        }

        private void btnsuancc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmancc.Text)) return;

            NhaCungCap ncc = new NhaCungCap()
            {
                MaNCC = txtmancc.Text, // Mã không được sửa
                TenNCC = txttenncc.Text,
                SDT = txtsdtncc.Text,
                Email = txtemailncc.Text,
                DiaChi = txtdiachincc.Text
            };

            string ketqua = _bll.SuaNhaCungCap(ncc);
            MessageBox.Show(ketqua);

            if (ketqua.Contains("thành công"))
            {
                LoadData();
                btnclearncc_Click(this, EventArgs.Empty);
            }
        }

        private void btnxoancc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmancc.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa NCC: {txttenncc.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                string ketqua = _bll.XoaNhaCungCap(txtmancc.Text);
                MessageBox.Show(ketqua);

                if (ketqua.Contains("thành công"))
                {
                    LoadData();
                    btnclearncc_Click(this, EventArgs.Empty);
                }
            }
        }

        private void btnclearncc_Click(object sender, EventArgs e)
        {
            txtmancc.Enabled = true; // Cho phép nhập lại Mã
            txtmancc.Clear();
            txttenncc.Clear();
            txtsdtncc.Clear();
            txtemailncc.Clear();
            txtdiachincc.Clear();

            txtmancc.Focus();
        }

        private void dgvncc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvncc.Rows[e.RowIndex];

                txtmancc.Text = row.Cells[0].Value?.ToString();
                txttenncc.Text = row.Cells[1].Value?.ToString();
                txtsdtncc.Text = row.Cells[2].Value?.ToString();
                txtemailncc.Text = row.Cells[3].Value?.ToString();
                txtdiachincc.Text = row.Cells[4].Value?.ToString();

                // Khóa mã NCC lại không cho sửa
                txtmancc.Enabled = false;
            }
        }

        private void txttimkiemncc_TextChanged(object sender, EventArgs e)
        {
            string keyword = txttimkiemncc.Text.ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                dgvncc.DataSource = _listNCC;
            }
            else
            {
                var ketqua = _listNCC.Where(x =>
                    x.MaNCC.ToLower().Contains(keyword) ||
                    x.TenNCC.ToLower().Contains(keyword)
                ).ToList();

                dgvncc.DataSource = ketqua;
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
