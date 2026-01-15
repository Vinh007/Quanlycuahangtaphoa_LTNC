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
    public partial class Customers : Form
    {
        private KhachHangBLL _bll = new KhachHangBLL();
        // List tạm để lưu dữ liệu phục vụ tìm kiếm nhanh
        private List<KhachHang> _listKH = new List<KhachHang>();
        public Customers()
        {
            InitializeComponent();
            ConfigGridView();
        }

        private void ConfigGridView()
        {
            dgvttkh.AutoGenerateColumns = false;
            // Đảm bảo DataPropertyName khớp chính xác với tên thuộc tính trong Class Entity KhachHang
            dgvttkh.Columns.Clear();
            dgvttkh.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã KH", DataPropertyName = "MaKH" });
            dgvttkh.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Khách Hàng", DataPropertyName = "TenKH", Width = 200 });
            dgvttkh.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SĐT", DataPropertyName = "SDT" });
            dgvttkh.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Địa Chỉ", DataPropertyName = "DiaChi", Width = 250 });
        }
        private void Customers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _listKH = _bll.GetKhachHangs();
                dgvttkh.DataSource = _listKH;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnthemkh_Click(object sender, EventArgs e)
        {
            // Validate dữ liệu
            if (string.IsNullOrEmpty(txtmakh.Text) || string.IsNullOrEmpty(txttenkh.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên khách hàng!", "Cảnh báo");
                return;
            }

            KhachHang kh = new KhachHang()
            {
                MaKH = txtmakh.Text,
                TenKH = txttenkh.Text,
                SDT = txtsdtkh.Text,
                DiaChi = txtdckh.Text
            };

            string ketqua = _bll.ThemKhachHang(kh);
            MessageBox.Show(ketqua);

            if (ketqua.Contains("thành công"))
            {
                LoadData();
                btnclearkh_Click(null, null); // Clear form sau khi thêm
            }
        }

        private void btnsuakh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmakh.Text)) return;

            KhachHang kh = new KhachHang()
            {
                MaKH = txtmakh.Text, // Mã không sửa được (thường là khóa chính)
                TenKH = txttenkh.Text,
                SDT = txtsdtkh.Text,
                DiaChi = txtdckh.Text
            };

            string ketqua = _bll.SuaKhachHang(kh);
            MessageBox.Show(ketqua);

            if (ketqua.Contains("thành công"))
            {
                LoadData();
                btnclearkh_Click(null, null);
            }
        }
        private void btnxoakh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmakh.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng {txttenkh.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                string ketqua = _bll.XoaKhachHang(txtmakh.Text);
                MessageBox.Show(ketqua);

                if (ketqua.Contains("thành công"))
                {
                    LoadData();
                    btnclearkh_Click(null, null);
                }
            }
        }

        private void btnclearkh_Click(object sender, EventArgs e)
        {
            txtmakh.Enabled = true; // Cho phép nhập lại Mã khi clear (để thêm mới)
            txtmakh.Clear();
            txttenkh.Clear();
            txtsdtkh.Clear();
            txtdckh.Clear();
            txtmakh.Focus();
        }

        private void dgvttkh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Kiểm tra không bấm vào header
            {
                DataGridViewRow row = dgvttkh.Rows[e.RowIndex];

                txtmakh.Text = row.Cells[0].Value?.ToString();
                txttenkh.Text = row.Cells[1].Value?.ToString();
                txtsdtkh.Text = row.Cells[2].Value?.ToString();
                txtdckh.Text = row.Cells[3].Value?.ToString();

                // Khi chọn sửa/xóa thì KHÔNG được sửa Mã (khóa chính)
                txtmakh.Enabled = false;
            }
        }

        private void txttimkiemkh_TextChanged(object sender, EventArgs e)
        {
            string keyword = txttimkiemkh.Text.ToLower(); // Chuyển từ khóa về chữ thường

            if (string.IsNullOrEmpty(keyword))
            {
                dgvttkh.DataSource = _listKH; // Nếu rỗng thì hiện lại tất cả
            }
            else
            {
                // Lọc trong List đã tải lên RAM
                var ketqua = _listKH.Where(x => x.MaKH.ToLower().Contains(keyword) || x.TenKH.ToLower().Contains(keyword)).ToList();

                dgvttkh.DataSource = ketqua;
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
