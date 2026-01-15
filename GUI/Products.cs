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
using System.Collections.Generic;

namespace GUI
{
    public partial class Products : Form
    {
        private SanPhamBLL _bll = new SanPhamBLL();

        // List chính để hiển thị lên lưới
        private List<SanPham> _listSP_RAM = new List<SanPham>();

        // List phụ để lưu những ID mà người dùng đã bấm Xóa (để tí nữa bấm Lưu thì xóa trong DB)
        private List<string> _listDeletedIDs = new List<string>();
        public Products()
        {
            InitializeComponent();
            ConfigControls();
        }

        private void ConfigControls()
        {
            // 1. Tự động sinh cột = false (Để mình tự add code cho chuẩn)
            dgvttsp.AutoGenerateColumns = false;
            dgvttsp.Columns.Clear(); // Xóa hết cột cũ nếu có

            // 2. Add cột và Map dữ liệu (Quan trọng nhất là DataPropertyName)
            // Cú pháp: Add("Tên cột code", "Tên hiển thị header");
            // Sau đó gán DataPropertyName = "Tên biến trong Entity SanPham"

            var colMa = dgvttsp.Columns.Add("MaSP", "Mã SP");
            dgvttsp.Columns[colMa].DataPropertyName = "MaSP"; // <--- Phải trùng y hệt bên Entity

            var colTen = dgvttsp.Columns.Add("TenSP", "Tên SP");
            dgvttsp.Columns[colTen].DataPropertyName = "TenSP";

            var colDonVi = dgvttsp.Columns.Add("DonVi", "Đơn Vị");
            dgvttsp.Columns[colDonVi].DataPropertyName = "DonVi";

            var colSL = dgvttsp.Columns.Add("SoLuong", "Số Lượng");
            dgvttsp.Columns[colSL].DataPropertyName = "SoLuong";

            var colGiaBan = dgvttsp.Columns.Add("GiaBan", "Giá Bán");
            dgvttsp.Columns[colGiaBan].DataPropertyName = "GiaBan";
            dgvttsp.Columns[colGiaBan].DefaultCellStyle.Format = "N0"; // Format tiền

            var colGiaNhap = dgvttsp.Columns.Add("GiaNhap", "Giá Nhập");
            dgvttsp.Columns[colGiaNhap].DataPropertyName = "GiaNhap";
            dgvttsp.Columns[colGiaNhap].DefaultCellStyle.Format = "N0";

            var colToiThieu = dgvttsp.Columns.Add("ToiThieu", "Tối Thiểu");
            dgvttsp.Columns[colToiThieu].DataPropertyName = "ToiThieu";

            // 3. Cấu hình ComboBox Đơn vị (Nhập cứng)
            cbbdonvisp.Items.Clear();
            cbbdonvisp.Items.AddRange(new string[] { "Cái", "Hộp", "Thùng", "Chai", "Lốc", "Kg", "Gói", "Lon" });
            cbbdonvisp.SelectedIndex = -1;

            // 4. Cấu hình NumericUpDown
            nbrsolgsp.Minimum = 0; nbrsolgsp.Maximum = 9999999999;
            nbrtoithieusp.Minimum = 0; nbrtoithieusp.Maximum = 9999999999;
        }

        private void Products_Load(object sender, EventArgs e)
        {
            LoadDataToRAM();
        }

        private void LoadDataToRAM()
        {
            try
            {
                // Lấy dữ liệu từ DB lên RAM 1 lần
                _listSP_RAM = _bll.GetSanPhams();
                _listDeletedIDs.Clear(); // Reset list xóa
                BindGrid(_listSP_RAM);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void BindGrid(List<SanPham> listData)
        {
            dgvttsp.DataSource = null;
            dgvttsp.DataSource = listData;
        }
        private void btnthemsp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmasp.Text)) { MessageBox.Show("Chưa nhập Mã SP!"); txtmasp.Focus(); return; }
            if (string.IsNullOrEmpty(txttensp.Text)) { MessageBox.Show("Chưa nhập Tên SP!"); txttensp.Focus(); return; }
            if (cbbdonvisp.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Đơn vị!"); return; }
            if (nbrsolgsp.Value <= 0){MessageBox.Show("Vui lòng nhập Số lượng lớn hơn 0!"); nbrsolgsp.Focus(); return;}
            if (nbrtoithieusp.Value <= 0) { MessageBox.Show("Mức tối thiểu không được âm!"); nbrtoithieusp.Focus(); return; }
            if (string.IsNullOrEmpty(txtgiabansp.Text)) { MessageBox.Show("Chưa nhập Giá bán!"); txtgiabansp.Focus(); return; }
            if (string.IsNullOrEmpty(txtgianhapsp.Text)) { MessageBox.Show("Chưa nhập Giá nhập!"); txtgianhapsp.Focus(); return; }

            // Kiểm tra trùng Mã trong RAM
            if (_listSP_RAM.Any(x => x.MaSP.ToLower() == txtmasp.Text.Trim().ToLower()))
            {
                MessageBox.Show("Mã sản phẩm này đã tồn tại trong danh sách!");
                txtmasp.Focus();
                return;
            }
            // Kiểm tra trùng Tên trong RAM
            if (_listSP_RAM.Any(x => x.TenSP.ToLower() == txttensp.Text.Trim().ToLower()))
            {
                MessageBox.Show("Tên sản phẩm '" + txttensp.Text + "' đã tồn tại! Vui lòng nhập sản phẩm khác.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txttensp.Focus();
                return;
            }

            try
            {
                SanPham sp = new SanPham
                {
                    MaSP = txtmasp.Text.Trim(),
                    TenSP = txttensp.Text.Trim(),
                    DonVi = cbbdonvisp.Text
                };
                sp.SoLuong = (int)nbrsolgsp.Value;
                sp.ToiThieu = (int)nbrtoithieusp.Value;

                // Parse giá (Vì dùng TextBox nên phải cẩn thận)
                decimal giaBan = 0;
                decimal giaNhap = 0;
                decimal.TryParse(txtgiabansp.Text, out giaBan);
                decimal.TryParse(txtgianhapsp.Text, out giaNhap);

                sp.GiaBan = giaBan;
                sp.GiaNhap = giaNhap;

                // Thêm vào List RAM
                _listSP_RAM.Add(sp);

                // Refresh Grid
                BindGrid(_listSP_RAM);

                // Clear input
                btnclearsp.PerformClick();

                MessageBox.Show("Đã thêm sản phẩm vào danh sách (Lưu ý: Bấm 'Lưu' để đồng bộ CSDL)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập liệu: " + ex.Message);
            }
        }

        private void txttimkiemsp_TextChanged(object sender, EventArgs e)
        {
            string keyword = txttimkiemsp.Text.ToLower();

            // Lọc trên List RAM
            var listResult = _listSP_RAM.Where(x => x.MaSP.ToLower().Contains(keyword) || x.TenSP.ToLower().Contains(keyword)).ToList();
            BindGrid(listResult);
        }

        private void dgvttsp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvttsp.Rows[e.RowIndex];

                // Khi sửa thì KHÔNG được sửa Mã SP (để còn biết đường mà tìm)
                txtmasp.Text = row.Cells["MaSP"].Value?.ToString();
                txtmasp.Enabled = false; // Khóa mã lại

                txttensp.Text = row.Cells["TenSP"].Value?.ToString();
                cbbdonvisp.Text = row.Cells["DonVi"].Value?.ToString();

                if (row.Cells["SoLuong"].Value != null)
                    nbrsolgsp.Value = Convert.ToInt32(row.Cells["SoLuong"].Value);

                if (row.Cells["ToiThieu"].Value != null)
                    nbrtoithieusp.Value = Convert.ToInt32(row.Cells["ToiThieu"].Value);

                // Giá
                if (row.Cells["GiaBan"].Value != null)
                    txtgiabansp.Text = Convert.ToDecimal(row.Cells["GiaBan"].Value).ToString("N0"); // 100,000
                else txtgiabansp.Text = "0";

                if (row.Cells["GiaNhap"].Value != null)
                    txtgianhapsp.Text = Convert.ToDecimal(row.Cells["GiaNhap"].Value).ToString("N0");
                else txtgianhapsp.Text = "0";
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsuasp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmasp.Text)) return;

            // Tìm đối tượng trong List RAM
            var sp = _listSP_RAM.FirstOrDefault(x => x.MaSP == txtmasp.Text);

            if (sp != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Cập nhật thông tin
                    sp.TenSP = txttensp.Text;
                    sp.DonVi = cbbdonvisp.Text;
                    sp.SoLuong = (int)nbrsolgsp.Value;
                    sp.ToiThieu = (int)nbrtoithieusp.Value;

                    decimal giaBan = 0, giaNhap = 0;
                    decimal.TryParse(txtgiabansp.Text, out giaBan);
                    decimal.TryParse(txtgianhapsp.Text, out giaNhap);

                    sp.GiaBan = giaBan;
                    sp.GiaNhap = giaNhap;

                    // Refresh Grid (Để thấy thay đổi)
                    dgvttsp.Refresh();
                    MessageBox.Show("Đã cập nhật (Lưu ý: Bấm 'Lưu' để đồng bộ CSDL)!");

                    btnclearsp.PerformClick();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy sản phẩm trong danh sách!");
            }
        }

        private void btnxoasp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmasp.Text)) return;

            var sp = _listSP_RAM.FirstOrDefault(x => x.MaSP == txtmasp.Text);

            if (sp != null)
            {
                if (MessageBox.Show("Bạn có muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    // 1. Thêm mã vào danh sách cần xóa dưới DB
                    _listDeletedIDs.Add(sp.MaSP);

                    // 2. Xóa khỏi List hiển thị trên RAM
                    _listSP_RAM.Remove(sp);

                    BindGrid(new List<SanPham>()); // Reset binding
                    BindGrid(_listSP_RAM); // Bind lại

                    btnclearsp.PerformClick();
                }
            }
        }

        private void btnclearsp_Click(object sender, EventArgs e)
        {
            txtmasp.Clear();
            txtmasp.Enabled = true; // Cho phép nhập lại mã
            txttensp.Clear();
            cbbdonvisp.SelectedIndex = -1;
            nbrsolgsp.Value = 0;
            txtgiabansp.Clear();
            txtgianhapsp.Clear();
            nbrtoithieusp.Value = 0;
            txtmasp.Focus();
        }

        private void btnluusp_Click(object sender, EventArgs e)
        {
            // Gọi BLL để đồng bộ
            string ketQua = _bll.SyncData(_listSP_RAM, _listDeletedIDs);
            MessageBox.Show(ketQua);

            if (ketQua.Contains("thành công"))
            {
                // Sau khi lưu thành công thì load lại sạch sẽ từ DB để đảm bảo đồng bộ
                LoadDataToRAM();
            }
        }

        private void nbrsolgsp_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
