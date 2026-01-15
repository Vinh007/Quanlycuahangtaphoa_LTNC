using BLL;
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

namespace GUI
{
    public partial class Sales_Invoice : Form
    {
        // Khai báo BLL và các danh sách dùng chung (Cache RAM)
        private BanHangBLL _bll = new BanHangBLL();
        private List<SanPham> _listSanPhamRAM = new List<SanPham>();// Lưu SP trên RAM
        private List<KhachHang> _listKhachHangRAM = new List<KhachHang>(); // Lưu KH trên RAM

        public Sales_Invoice()
        {
            InitializeComponent();
            ConfigControls();
        }

        private void ConfigControls()
        {
            // Cấu hình NumericUpDown (Validation ngay trên giao diện)
            nbrsolghdbh.Minimum = 1;
            nbrsolghdbh.Maximum = 99;

            // Cấu hình DataGridView (Tạo cột bằng code nếu chưa kéo thả)
            dgvhdbh.AutoGenerateColumns = false;
            if (dgvhdbh.Columns.Count == 0)
            {
                dgvhdbh.Columns.Add("MaSP", "Mã SP");
                dgvhdbh.Columns.Add("TenSP", "Tên SP");
                dgvhdbh.Columns.Add("DonVi", "Đơn Vị");
                dgvhdbh.Columns.Add("GiaBan", "Giá Bán");
                dgvhdbh.Columns.Add("SoLuong", "Số Lượng");
                dgvhdbh.Columns.Add("ThanhTien", "Thành Tiền");

                // Ẩn cột Giá và Thành tiền định dạng số
                dgvhdbh.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgvhdbh.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }
        private void btnluuhdbh_Click(object sender, EventArgs e)
        {
            // 1. Check Validate Header
            if (string.IsNullOrEmpty(txtmabill.Text))
            {
                MessageBox.Show("Chưa nhập Mã hóa đơn!");
                txtmabill.Focus();
                return;
            }
            if (cbbmakhhdbh.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn Khách hàng!");
                return;
            }
            if (dgvhdbh.Rows.Count == 0 || (dgvhdbh.Rows.Count == 1 && dgvhdbh.Rows[0].IsNewRow))
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm nào!");
                return;
            }

            try
            {
                // 2. Tạo đối tượng Hóa Đơn
                HoaDonBan hd = new HoaDonBan
                {
                    MaHDB = txtmabill.Text.Trim(),
                    MaKH = cbbmakhhdbh.SelectedValue?.ToString() ?? string.Empty,
                    NgayBan = dthdbh.Value
                };

                // Tính Tổng Tiền (Grand Total) từ lưới
                decimal tongTien = 0;
                foreach (DataGridViewRow row in dgvhdbh.Rows)
                {
                    if (row.Cells["ThanhTien"].Value != null)
                        tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                }
                hd.TongTien = tongTien;

                // 3. Tạo List Chi Tiết
                List<ChiTietHoaDonBan> listCT = new List<ChiTietHoaDonBan>();
                foreach (DataGridViewRow row in dgvhdbh.Rows)
                {
                    if (row.Cells["MaSP"].Value != null)
                    {
                        var maSP = row.Cells["MaSP"].Value?.ToString();
                        if (maSP == null) continue;

                        // Safely parse SoLuong and GiaBan, defaulting to 0 if null or empty
                        int soLuong = int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out var sl) ? sl : 0;
                        decimal giaBan = decimal.TryParse(row.Cells["GiaBan"].Value?.ToString(), out var gb) ? gb : 0m;

                        ChiTietHoaDonBan ct = new ChiTietHoaDonBan
                        {
                            MaHDB = hd.MaHDB,
                            MaSP = row.Cells["MaSP"].Value?.ToString() ?? string.Empty,
                            SoLuong = soLuong,
                            DonGia = giaBan,
                            ThanhTien = soLuong * giaBan
                        };
                        listCT.Add(ct);
                    }
                }

                // 4. Gọi BLL xử lý Transaction
                string ketQua = _bll.ThanhToanHoaDon(hd, listCT);
                MessageBox.Show(ketQua);

                if (ketQua.Contains("thành công"))
                {
                    btnclearhdbh.PerformClick(); // Reset form sau khi lưu
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void Sales_Invoice_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Load Khách hàng vào RAM và đổ vào ComboBox
                _listKhachHangRAM = _bll.GetKhachHangs();
                cbbmakhhdbh.DataSource = _listKhachHangRAM;
                cbbmakhhdbh.DisplayMember = "MaKH";
                cbbmakhhdbh.ValueMember = "MaKH";
                cbbmakhhdbh.SelectedIndex = -1;

                // 2. Load Sản phẩm vào RAM và đổ vào ComboBox
                _listSanPhamRAM = _bll.GetSanPhams();
                cbbmasphdbh.DataSource = _listSanPhamRAM;
                cbbmasphdbh.DisplayMember = "MaSP";
                cbbmasphdbh.ValueMember = "MaSP";
                cbbmasphdbh.SelectedIndex = -1;

                // 3. Reset các ô text
                ClearInputs();
                txtmabill.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void cbbmasphdbh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbmasphdbh.SelectedIndex != -1 && cbbmasphdbh.SelectedItem is SanPham sp)
            {
                // Đổ dữ liệu SP
                txttensphdbh.Text = sp.TenSP;
                txtdonvihdbh.Text = sp.DonVi;
                txtgbhdbh.Text = sp.GiaBan.ToString("N0");

                // Reset số lượng về 1
                nbrsolghdbh.Value = 1;

                // Tính tạm thành tiền cho 1 sản phẩm
                CalculateLineTotal();
            }
            else
            {
                txttensphdbh.Clear();
                txtdonvihdbh.Clear();
                txtgbhdbh.Clear();
                txtthanhtienhdbh.Text = "0";
            }
        }

        private void btnthemhdbh_Click(object sender, EventArgs e)
        {
            // 1. Validate
            if (string.IsNullOrEmpty(txtmabill.Text))
            {
                MessageBox.Show("Chưa nhập Mã hóa đơn!");
                txtmabill.Focus();
                return;
            }
            if (cbbmasphdbh.SelectedIndex == -1) { MessageBox.Show("Chưa chọn sản phẩm!"); cbbmasphdbh.Focus() ; return; }
            if (nbrsolghdbh.Value < 1 || nbrsolghdbh.Value > 99) { MessageBox.Show("Số lượng phải từ 1-99!"); return; }
            if (cbbmakhhdbh.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn Khách hàng!");
                cbbmakhhdbh.Focus();
                return;
            }

            string maSP = cbbmasphdbh.Text;
            string tenSP = txttensphdbh.Text;
            string donVi = txtdonvihdbh.Text;
            int soLuong = (int)nbrsolghdbh.Value;
            decimal giaBan;
            // Replace this line:
            // decimal giaBan = (cbbmasphdbh.SelectedItem as SanPham).GiaBan;
            // With this safer version to avoid CS8602:
            var selectedSanPham = cbbmasphdbh.SelectedItem as SanPham;
            if (selectedSanPham == null)
            {
                MessageBox.Show("Chưa chọn sản phẩm!");
                return;
            }
            giaBan = selectedSanPham.GiaBan;
            decimal thanhTien = soLuong * giaBan;

            // 2. Kiểm tra trùng trong Grid (Cộng dồn)
            foreach (DataGridViewRow row in dgvhdbh.Rows)
            {
                if (row.Cells["MaSP"].Value?.ToString() == maSP)
                {
                    int slCu = int.Parse(row.Cells["SoLuong"].Value?.ToString() ?? string.Empty);
                    int slMoi = slCu + soLuong;

                    if (slMoi > 99)
                    {
                        MessageBox.Show($"Tổng số lượng sản phẩm này vượt quá 99 ({slMoi}). Vui lòng kiểm tra lại!");
                        return;
                    }

                    row.Cells["SoLuong"].Value = slMoi;
                    row.Cells["ThanhTien"].Value = slMoi * giaBan;

                    // Reset input sau khi thêm
                    ResetProductInput();
                    return;
                }
            }

            // 3. Thêm mới vào Grid
            dgvhdbh.Rows.Add(maSP, tenSP, donVi, giaBan, soLuong, thanhTien);
            ResetProductInput();

            MessageBox.Show("Đã thêm sản phẩm vào hóa đơn(Nho luu de dong bo CSDL)!");
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbmakhhdbh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbmakhhdbh.SelectedIndex != -1 && cbbmakhhdbh.SelectedItem is KhachHang kh)
            {
                // Đổ dữ liệu từ RAM ra textbox (ReadOnly)
                txttenkhhdbh.Text = kh.TenKH;
                txtsdthdbh.Text = kh.SDT;
                txtdcnhdbh.Text = kh.DiaChi;
            }
            else
            {
                txttenkhhdbh.Clear();
                txtsdthdbh.Clear();
                txtdcnhdbh.Clear();
            }
        }

        private void nbrsolghdbh_ValueChanged(object sender, EventArgs e)
        {
            // Kiểm tra validate thủ công (dù control đã chặn)
            if (nbrsolghdbh.Value < 1 || nbrsolghdbh.Value > 99)
            {
                MessageBox.Show("Số lượng nhập không hợp lệ! (Từ 1 - 99)");
                nbrsolghdbh.Value = 1; // Reset về 1
                return;
            }
            CalculateLineTotal();
        }

        private void CalculateLineTotal()
        {
            if (!string.IsNullOrEmpty(txtgbhdbh.Text))
            {
                decimal giaBan = decimal.Parse(txtgbhdbh.Text); // Đã format N0 thì cẩn thận khi parse
                // Cách an toàn lấy giá gốc:
                var sp = cbbmasphdbh.SelectedItem as SanPham;
                if (sp != null)
                {
                    decimal thanhTien = sp.GiaBan * nbrsolghdbh.Value;
                    txtthanhtienhdbh.Text = thanhTien.ToString("N0");
                }
            }
        }

        private void btnsuahdbh_Click(object sender, EventArgs e)
        {
            if (dgvhdbh.CurrentRow != null && !dgvhdbh.CurrentRow.IsNewRow)
            {
                // Lấy giá trị từ form đè vào dòng đang chọn
                if (cbbmasphdbh.SelectedIndex == -1) return;

                DataGridViewRow row = dgvhdbh.CurrentRow;

                // Cập nhật lại thông tin (trong trường hợp người dùng chọn mã SP khác thì coi như đổi sản phẩm)
                row.Cells["MaSP"].Value = cbbmasphdbh.Text;
                row.Cells["TenSP"].Value = txttensphdbh.Text;
                row.Cells["DonVi"].Value = txtdonvihdbh.Text;

                int soLuong = (int)nbrsolghdbh.Value;
                var selectedSanPham = cbbmasphdbh.SelectedItem as SanPham;
                if (selectedSanPham == null)
                {
                    MessageBox.Show("Chưa chọn sản phẩm!");
                    return;
                }
                decimal giaBan = selectedSanPham.GiaBan;

                row.Cells["SoLuong"].Value = soLuong;
                row.Cells["GiaBan"].Value = giaBan;
                row.Cells["ThanhTien"].Value = soLuong * giaBan;

                MessageBox.Show("Đã cập nhật dòng dữ liệu!");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa trong danh sach!");
            }
        }

        private void btnxoahdbh_Click(object sender, EventArgs e)
        {
            if (dgvhdbh.CurrentRow != null && !dgvhdbh.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Bạn muốn xóa sản phẩm này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvhdbh.Rows.Remove(dgvhdbh.CurrentRow);
                }
            }
        }

        private void btnclearhdbh_Click(object sender, EventArgs e)
        {
            // Xóa trắng các input
            ClearInputs();

            // Xóa lưới
            //dgvhdbh.Rows.Clear();

            // Focus lại mã bill
            txtmabill.Focus();

            // Theo yêu cầu: Clear xong thì chọn lưới không đổ ngược dữ liệu nữa
            // (Thực tế: Việc đổ dữ liệu nằm ở sự kiện CellClick, khi clear selection thì nó tự không đổ)
            dgvhdbh.ClearSelection();
        }

        private void txttimkiemhdbh_TextChanged(object sender, EventArgs e)
        {
            string keyword = txttimkiemhdbh.Text.ToLower();

            foreach (DataGridViewRow row in dgvhdbh.Rows)
            {
                if (!row.IsNewRow)
                {
                    // Tìm theo Mã SP hoặc Tên SP trong giỏ
                    string maSP = row.Cells["MaSP"].Value?.ToString()?.ToLower() ?? "";
                    string tenSP = row.Cells["TenSP"].Value?.ToString()?.ToLower() ?? "";

                    bool visible = maSP.Contains(keyword) || tenSP.Contains(keyword);
                    row.Visible = visible;
                }
            }
        }

        private void dgvhdbh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ đổ dữ liệu khi click vào dòng hợp lệ và không phải lúc vừa Clear xong
            if (e.RowIndex >= 0 && dgvhdbh.Rows[e.RowIndex].Cells["MaSP"].Value != null)
            {
                DataGridViewRow row = dgvhdbh.Rows[e.RowIndex];

                // Đổ lại combobox Mã SP -> Tự động kích hoạt SelectedIndexChanged -> Tự điền tên, đơn vị, giá
                cbbmasphdbh.SelectedValue = row.Cells["MaSP"].Value.ToString();

                // Đổ lại số lượng
                nbrsolghdbh.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value);
            }
        }
        private void ResetProductInput()
        {
            cbbmasphdbh.SelectedIndex = -1;
            nbrsolghdbh.Value = 1;
            txtthanhtienhdbh.Text = "0";
            cbbmasphdbh.Focus();
        }

        // Hàm phụ trợ: Clear toàn bộ input (dùng cho btnClear)
        private void ClearInputs()
        {
            txtmabill.Clear();
            cbbmakhhdbh.SelectedIndex = -1;
            // Textbox readonly tự xóa khi combo index = -1

            dthdbh.Value = DateTime.Now;

            ResetProductInput();
            txttimkiemhdbh.Clear();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}