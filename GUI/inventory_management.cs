using Entity;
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


namespace GUI
{
    public partial class inventory_management : Form
    {
        // Sử dụng lại SanPhamBLL (Tái sử dụng code, không cần viết lại)
        private SanPhamBLL _bll = new SanPhamBLL();

        // List lưu dữ liệu trên RAM để tìm kiếm cho nhanh
        private List<SanPham> _listKho_RAM = new List<SanPham>();
        public inventory_management()
        {
            InitializeComponent();
            ConfigControls();
        }

        private void ConfigControls()
        {
            // 1. Cấu hình DataGridView (Giống form Products nhưng ít cột hơn nếu muốn)
            dgvtt.AutoGenerateColumns = false;
            dgvtt.Columns.Clear();

            // Cấu hình cột (Đảm bảo DataPropertyName khớp với Entity SanPham)
            var colMa = dgvtt.Columns.Add("MaSP", "Mã SP");
            dgvtt.Columns[colMa].DataPropertyName = "MaSP";

            var colTen = dgvtt.Columns.Add("TenSP", "Tên Sản Phẩm");
            dgvtt.Columns[colTen].DataPropertyName = "TenSP";
            dgvtt.Columns[colTen].Width = 150;

            var colDonVi = dgvtt.Columns.Add("DonVi", "Đơn Vị"); // Nhớ là DonVi nhé
            dgvtt.Columns[colDonVi].DataPropertyName = "DonVi";

            var colSL = dgvtt.Columns.Add("SoLuong", "Tồn Kho");
            dgvtt.Columns[colSL].DataPropertyName = "SoLuong";
            dgvtt.Columns[colSL].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colToiThieu = dgvtt.Columns.Add("ToiThieu", "Mức Tối Thiểu");
            dgvtt.Columns[colToiThieu].DataPropertyName = "ToiThieu";
            dgvtt.Columns[colToiThieu].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 2. Set ReadOnly cho các control hiển thị chi tiết (Như bạn yêu cầu)
            txttsptt.ReadOnly = true;
            txtdvtt.ReadOnly = true;
            txtgbtt.ReadOnly = true;
            nbrsolgkhott.ReadOnly = true; nbrsolgkhott.Increment = 0; // Chặn nút lên xuống
            nbrtoithieutt.ReadOnly = true; nbrtoithieutt.Increment = 0;
            txtcanhbao.ReadOnly = true;

            // Format màu chữ cho đẹp
            txtcanhbao.Font = new Font(txtcanhbao.Font, FontStyle.Bold);
            txtcanhbao.TextAlign = HorizontalAlignment.Center;
        }
        private void inventory_management_Load(object sender, EventArgs e)
        {
            LoadDataFromDB();
            cbbmatt.Focus();
        }

        private void LoadDataFromDB()
        {
            try
            {
                _listKho_RAM = _bll.GetSanPhams(); // Lấy tất cả sản phẩm

                // 1. Đổ dữ liệu vào Grid
                BindGrid(_listKho_RAM);

                // 2. Đổ dữ liệu vào ComboBox Mã SP
                FillComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu kho: " + ex.Message);
            }
        }

        private void BindGrid(List<SanPham> data)
        {
            dgvtt.DataSource = null;
            dgvtt.DataSource = data;
        }

        private void FillComboBox()
        {
            cbbmatt.DataSource = _listKho_RAM;
            cbbmatt.DisplayMember = "MaSP"; // Hiển thị Mã
            cbbmatt.ValueMember = "MaSP";   // Giá trị cũng là Mã
            cbbmatt.SelectedIndex = -1;     // Mặc định chưa chọn gì
        }
        private void cbbmatt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbmatt.SelectedIndex == -1 || cbbmatt.SelectedValue == null) return;

            string? maDuocChon = cbbmatt.SelectedValue as string;
            if (string.IsNullOrEmpty(maDuocChon)) return;

            // Tìm thông tin trong RAM (Nhanh hơn gọi lại DB)
            var sp = _listKho_RAM.FirstOrDefault(x => x.MaSP == maDuocChon);

            if (sp != null)
            {
                // Đổ dữ liệu ra các control
                txttsptt.Text = sp.TenSP;
                txtdvtt.Text = sp.DonVi;
                txtgbtt.Text = sp.GiaBan.ToString("N0"); // Format tiền
                nbrsolgkhott.Value = sp.SoLuong;
                nbrtoithieutt.Value = sp.ToiThieu;

                // --- LOGIC CẢNH BÁO TỒN KHO ---
                CheckCanhBao(sp.SoLuong, sp.ToiThieu);
            }
        }
        private void CheckCanhBao(int soLuongHienTai, int mucToiThieu)
        {
            if (soLuongHienTai < mucToiThieu)
            {
                txtcanhbao.Text = "TỒN KHO THẤP";
                txtcanhbao.BackColor = Color.Red;
                txtcanhbao.ForeColor = Color.White;
            }
            else
            {
                txtcanhbao.Text = "TỒN KHO KHẢ DỤNG";
                txtcanhbao.BackColor = Color.LightGreen;
                txtcanhbao.ForeColor = Color.Black;
            }
        }

        private void txttimkiemtt_TextChanged(object sender, EventArgs e)
        {
            string keyword = txttimkiemtt.Text.ToLower();

            // Lọc dữ liệu
            var ketQua = _listKho_RAM.Where(x => x.MaSP.ToLower().Contains(keyword) || x.TenSP.ToLower().Contains(keyword)
            ).ToList();

            BindGrid(ketQua);
        }

        private void btnclearsp_Click(object sender, EventArgs e)
        {
            cbbmatt.SelectedIndex = -1;
            txttsptt.Clear();
            txtdvtt.Clear();
            txtgbtt.Clear();
            nbrsolgkhott.Value = 0;
            nbrtoithieutt.Value = 0;
            txtcanhbao.Clear();
            txtcanhbao.BackColor = SystemColors.Control; // Trả về màu mặc định

            txttimkiemtt.Clear();
            BindGrid(_listKho_RAM); // Reset lưới về ban đầu

            cbbmatt.Focus();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtcanhbao_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
