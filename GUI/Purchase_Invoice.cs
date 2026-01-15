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
    public partial class Purchase_Invoice : Form
    {
        // Khởi tạo BLL
        private NhapHangBLL _bll = new NhapHangBLL();
        // Thêm biến cờ để chặn sự kiện nhảy lung tung ---
        private bool _isBinding = false;

        // Dùng BindingSource để quản lý dữ liệu trên Grid mượt mà hơn (Best Practice)
        private BindingSource _srcHoaDonChiTiet = new BindingSource();

        private List<SanPham>? _listSanPhamRAM;
        private List<NhaCungCap>? _listNhaCungCapRAM;

       
        public Purchase_Invoice()
        {
            InitializeComponent();
            ConfigControls();
        }

        private void ConfigControls()
        {
            // --- XỬ LÝ YÊU CẦU CỦA BẠN: KHÓA SỐ LƯỢNG ---
            // ReadOnly = true vẫn bấm nút lên xuống được. 
            // Enabled = false sẽ chặn hoàn toàn.
            nbrsolghdnh.Enabled = false;
            nbrsolghdnh.Minimum = 0;
            nbrsolghdnh.Maximum = 999999;

            // Các ô khác chỉ đọc
            txttensphdnh.ReadOnly = true;
            txtdonvihdnh.ReadOnly = true;
            txtgianhaphdnh.ReadOnly = true;
            txtchiphihdnh.ReadOnly = true;
            txttncchdnh.ReadOnly = true;

            // Cấu hình DataGridView
            dgvtthdnh.AutoGenerateColumns = false;
            // Xóa cột cũ để tránh lỗi chồng chéo
            dgvtthdnh.Columns.Clear();

            // 1. Mã SP
            DataGridViewTextBoxColumn colMaSP = new DataGridViewTextBoxColumn();
            colMaSP.Name = "MaSP";
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.HeaderText = "Mã SP";
            dgvtthdnh.Columns.Add(colMaSP);

            // 2. Tên SP
            DataGridViewTextBoxColumn colTenSP = new DataGridViewTextBoxColumn();
            colTenSP.Name = "TenSP";
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.HeaderText = "Tên Sản Phẩm";
            colTenSP.Width = 150;
            dgvtthdnh.Columns.Add(colTenSP);

            // 3. Đơn Vị
            dgvtthdnh.Columns.Add("DonVi", "Đơn Vị");
            dgvtthdnh.Columns["DonVi"].DataPropertyName = "DonVi";

            // 4. Giá Nhập (Format tiền tệ)
            dgvtthdnh.Columns.Add("GiaNhap", "Giá Nhập");
            dgvtthdnh.Columns["GiaNhap"].DataPropertyName = "GiaNhap";
            dgvtthdnh.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";

            // 5. Số Lượng
            dgvtthdnh.Columns.Add("SoLuong", "Số Lượng");
            dgvtthdnh.Columns["SoLuong"].DataPropertyName = "SoLuong";

            // 6. Chi Phí (Thành Tiền)
            dgvtthdnh.Columns.Add("ChiPhi", "Chi Phí");
            dgvtthdnh.Columns["ChiPhi"].DataPropertyName = "ThanhTien"; // Lưu ý: Mapping logic
            dgvtthdnh.Columns["ChiPhi"].DefaultCellStyle.Format = "N0";
        }
        private void Purchase_Invoice_Load(object sender, EventArgs e)
        {
            try
            {
                // Load dữ liệu ban đầu
                LoadDataCombobox();
                ClearInputs();
                txtmahdnh.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataCombobox()
        {
            // Load Nhà Cung Cấp
            _listNhaCungCapRAM = _bll.GetNhaCungCaps();
            cbbmncchdnh.DataSource = _listNhaCungCapRAM;
            cbbmncchdnh.DisplayMember = "MaNCC";
            cbbmncchdnh.ValueMember = "MaNCC";
            cbbmncchdnh.SelectedIndex = -1;

            // Load Sản Phẩm
            _listSanPhamRAM = _bll.GetSanPhams();
            cbbmasphdnh.DataSource = _listSanPhamRAM;
            cbbmasphdnh.DisplayMember = "MaSP";
            cbbmasphdnh.ValueMember = "MaSP";
            cbbmasphdnh.SelectedIndex = -1;
        }
        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbmncchdnh_SelectedIndexChanged(object sender, EventArgs e)
        {
            // --- SỬA: Nếu đang binding từ Grid lên thì không chạy logic này ---
            if (_isBinding) return;

            if (cbbmncchdnh.SelectedIndex != -1 && cbbmncchdnh.SelectedItem is NhaCungCap ncc)
            {
                txttncchdnh.Text = ncc.TenNCC;
            }
            else
            {
                txttncchdnh.Clear();
            }
        }

        private void cbbmasphdnh_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cbbmasphdnh.SelectedIndex != -1 && cbbmasphdnh.SelectedItem is SanPham sp)
            //{
            //    txttensphdnh.Text = sp.TenSP;
            //    txtdonvihdnh.Text = sp.DonVi;
            //    txtgianhaphdnh.Text = sp.GiaNhap.ToString("N0");

            //    // --- SỬA LỖI LOGIC CỦA BẠN TẠI ĐÂY ---
            //    // Bạn muốn lấy số lượng từ form Product (Entity SanPham).
            //    // Giả sử trong class SanPham bạn có thuộc tính 'SoLuong' (hoặc 'TonKho', 'QuyCach').
            //    // Nếu class SanPham chưa có, bạn cần thêm vào Entity nhé. 
            //    // Ở đây tôi ví dụ lấy thuộc tính SoLuong từ sp:

            //    // Nếu class SanPham của bạn không có field SoLuong, code sẽ báo đỏ dòng dưới.
            //    // Hãy thay sp.SoLuong bằng thuộc tính đúng, ví dụ sp.SoLuongTon
            //    nbrsolghdnh.Value = sp.SoLuong > 0 ? sp.SoLuong : 1;

            //    CalculateCost(); // Tính tiền ngay khi chọn
            //}
            //else
            //{
            //    ResetProductInput();
            //}

            // --- SỬA: Nếu đang binding từ Grid lên thì không chạy logic này ---
            // --- SỬA QUAN TRỌNG: Chặn sự kiện khi đang click Grid ---
            if (_isBinding) return;

            if (cbbmasphdnh.SelectedIndex != -1 && cbbmasphdnh.SelectedItem is SanPham sp)
            {
                txttensphdnh.Text = sp.TenSP;
                txtdonvihdnh.Text = sp.DonVi;
                txtgianhaphdnh.Text = sp.GiaNhap.ToString("N0");

                // Logic lấy số lượng tồn
                // Lưu ý: Đảm bảo class SanPham có thuộc tính SoLuong (hoặc SoLuongTon)
                nbrsolghdnh.Value = sp.SoLuong > 0 ? sp.SoLuong : 1;

                CalculateCost();
            }
            else
            {
                ResetProductInput();
            }

        }
        private void nbrsolghdnh_ValueChanged(object sender, EventArgs e)
        {
            //CalculateCost();
            // --- SỬA: Chặn tính toán lại nếu đang binding (tùy chọn, nhưng nên chặn) ---
            if (_isBinding) return;
            CalculateCost();
        }

        private void CalculateCost()
        {
            //// Lấy giá trị an toàn
            //decimal soLuong = nbrsolghdnh.Value;

            //// Parse giá nhập từ textbox (hoặc lấy từ object SP nếu lưu biến toàn cục)
            //// Lấy từ textbox cho tiện vì đã format, nhưng phải parse ngược lại
            //decimal giaNhap = 0;
            //if (cbbmasphdnh.SelectedItem is SanPham sp)
            //{
            //    giaNhap = sp.GiaNhap;
            //}

            //decimal chiPhi = soLuong * giaNhap;
            //txtchiphihdnh.Text = chiPhi.ToString("N0");

            // Lấy giá trị an toàn
            decimal soLuong = nbrsolghdnh.Value;

            // Parse giá từ textbox (vì nó đang format chuỗi N0)
            decimal giaNhap = 0;
            if (!string.IsNullOrEmpty(txtgianhaphdnh.Text))
            {
                decimal.TryParse(txtgianhaphdnh.Text.Replace(",", "").Replace(".", ""), out giaNhap);
                // Hoặc lấy từ object gốc an toàn hơn:
                if (cbbmasphdnh.SelectedItem is SanPham sp) giaNhap = sp.GiaNhap;
            }

            decimal chiPhi = soLuong * giaNhap;
            txtchiphihdnh.Text = chiPhi.ToString("N0");

        }

        private void btnthemhdnh_Click(object sender, EventArgs e)
        {
            //// 1. Validate
            //if (string.IsNullOrEmpty(txtmahdnh.Text)) { MessageBox.Show("Chưa nhập Mã Hóa Đơn!"); txtmahdnh.Focus(); return; }
            //if (cbbmasphdnh.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Sản phẩm!"); return; }
            //if (cbbmncchdnh.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Nhà cung cấp!"); return; }

            //// 2. Lấy dữ liệu
            //SanPham? sp = cbbmasphdnh.SelectedItem as SanPham;
            //if (sp == null)
            //{
            //    MessageBox.Show("Chưa chọn Sản phẩm hợp lệ!");
            //    return;
            //}
            //string maSP = sp.MaSP;
            //string tenSP = sp.TenSP;
            //string donVi = sp.DonVi;
            //decimal giaNhap = sp.GiaNhap;
            //int soLuong = (int)nbrsolghdnh.Value; // Số lượng này đã bị khóa, lấy từ Product
            //decimal thanhTien = giaNhap * soLuong;

            //// 3. Kiểm tra trùng trong Grid
            //bool isExist = false;
            //foreach (DataGridViewRow row in dgvtthdnh.Rows)
            //{
            //    if (row.Cells["MaSP"].Value?.ToString() == maSP)
            //    {
            //        // Logic cũ: Cộng dồn. 
            //        // Logic mới của bạn: Số lượng cố định theo SP -> Có thể ghi đè hoặc báo lỗi.
            //        // Ở đây tôi giữ logic cập nhật lại dòng đó (Update)
            //        row.Cells["SoLuong"].Value = soLuong;
            //        row.Cells["ChiPhi"].Value = thanhTien;
            //        isExist = true;
            //        break;
            //    }
            //}

            //// 4. Nếu chưa có thì thêm mới
            //if (!isExist)
            //{
            //    // Add đúng thứ tự cột đã khai báo ở ConfigControls
            //    dgvtthdnh.Rows.Add(maSP, tenSP, donVi, giaNhap, soLuong, thanhTien);
            //}

            //CalculateTotalInvoice(); // Nếu bạn có hiển thị tổng tiền cả hóa đơn ở đâu đó

            //cbbmasphdnh.SelectedIndex = -1;
            //txttensphdnh.Clear();
            //txtdonvihdnh.Clear();
            //txtgianhaphdnh.Clear();
            //nbrsolghdnh.Value = 0;
            //txtchiphihdnh.Clear();
            //txtmahdnh.Clear();
            //txttncchdnh.Clear();
            //cbbmncchdnh.SelectedIndex = -1;
            //txtmahdnh.Focus();
            //txtchiphihdnh.Text = "0";
            //MessageBox.Show("Đã thêm sản phẩm vào danh sách!(Nho luu de dong bo CDSL)!");

            if (string.IsNullOrEmpty(txtmahdnh.Text)) { MessageBox.Show("Chưa nhập Mã Hóa Đơn!"); txtmahdnh.Focus(); return; }
            if (cbbmasphdnh.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Sản phẩm!"); return; }

            // Logic thêm vào Grid (Giữ nguyên logic của bạn)
            SanPham? sp = cbbmasphdnh.SelectedItem as SanPham;
            if (sp == null) return;

            string maSP = sp.MaSP;
            string tenSP = sp.TenSP;
            string donVi = sp.DonVi;
            decimal giaNhap = sp.GiaNhap;
            int soLuong = (int)nbrsolghdnh.Value;
            decimal thanhTien = giaNhap * soLuong;

            bool isExist = false;
            foreach (DataGridViewRow row in dgvtthdnh.Rows)
            {
                if (row.Cells["MaSP"].Value?.ToString() == maSP)
                {
                    row.Cells["SoLuong"].Value = soLuong;
                    row.Cells["ChiPhi"].Value = thanhTien;
                    isExist = true;
                    break;
                }
            }

            if (!isExist)
            {
                dgvtthdnh.Rows.Add(maSP, tenSP, donVi, giaNhap, soLuong, thanhTien);
            }

            // Clear input sản phẩm để nhập tiếp
            cbbmasphdnh.SelectedIndex = -1;
            ResetProductInput();
        }

        private void btnsuahdnh_Click(object sender, EventArgs e)
        {
            //// Vì bạn đã Khóa Số Lượng (lấy từ Product), nên nút Sửa này về lý thuyết
            //// chỉ có tác dụng nếu bạn cho phép chọn lại Mã SP khác vào dòng đó.
            //// Nhưng logic chuẩn là: Xóa dòng sai đi -> Thêm lại dòng đúng.

            //if (dgvtthdnh.CurrentRow != null && !dgvtthdnh.CurrentRow.IsNewRow)
            //{
            //    // Cập nhật lại thông tin từ các control đang chọn vào Grid
            //    DataGridViewRow row = dgvtthdnh.CurrentRow;

            //    // Logic: Lấy từ control đè vào Grid
            //    if (cbbmasphdnh.SelectedItem is SanPham sp)
            //    {
            //        row.Cells["MaSP"].Value = sp.MaSP;
            //        row.Cells["TenSP"].Value = sp.TenSP;
            //        row.Cells["DonVi"].Value = sp.DonVi;
            //        row.Cells["GiaNhap"].Value = sp.GiaNhap;
            //        row.Cells["SoLuong"].Value = nbrsolghdnh.Value; // Lấy giá trị (đã bị khóa)
            //        row.Cells["ChiPhi"].Value = decimal.Parse(txtchiphihdnh.Text); // Lấy chi phí mới

            //        MessageBox.Show("Đã cập nhật dòng dữ liệu!");
            //    }
            //}

            if (dgvtthdnh.CurrentRow != null && !dgvtthdnh.CurrentRow.IsNewRow)
            {
                DataGridViewRow row = dgvtthdnh.CurrentRow;

                // Cập nhật lại từ các control đang hiển thị
                row.Cells["SoLuong"].Value = nbrsolghdnh.Value;

                // Tính lại tiền
                decimal giaNhap = 0;
                decimal.TryParse(txtgianhaphdnh.Text.Replace(",", ""), out giaNhap); // Parse tạm
                if (cbbmasphdnh.SelectedItem is SanPham sp) giaNhap = sp.GiaNhap; // Lấy chuẩn

                decimal thanhTien = nbrsolghdnh.Value * giaNhap;
                row.Cells["ChiPhi"].Value = thanhTien;

                MessageBox.Show("Đã cập nhật!");
            }
        }

        private void btnxoahdnh_Click(object sender, EventArgs e)
        {
            if (dgvtthdnh.CurrentRow != null && !dgvtthdnh.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Bạn muốn xóa dòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvtthdnh.Rows.Remove(dgvtthdnh.CurrentRow);
                    ResetProductInput();
                }
            }
        }

        private void btnclearhdnh_Click(object sender, EventArgs e)
        {
            ClearInputs();
            //dgvtthdnh.Rows.Clear();
            txtmahdnh.Focus();
        }

        private void btnluuhdnh_Click(object sender, EventArgs e)
        {
            //if (dgvtthdnh.Rows.Count == 0 || (dgvtthdnh.Rows.Count == 1 && dgvtthdnh.Rows[0].IsNewRow))
            //{
            //    MessageBox.Show("Danh sách trống, không thể lưu!");
            //    return;
            //}

            //try
            //{
            //    // 1. Tạo đối tượng Hóa Đơn
            //    HoaDonNhap hd = new HoaDonNhap
            //    {
            //        MaHDNH = txtmahdnh.Text.Trim(),
            //        MaNCC = cbbmncchdnh.SelectedValue?.ToString() ?? string.Empty,
            //        NgayNhap = dthdnh.Value,
            //    };

            //    // Tính tổng tiền Header
            //    decimal tongTienCaHoaDon = 0;

            //    // 2. Tạo danh sách Chi Tiết
            //    List<ChiTietHoaDonNhap> listChiTiet = new List<ChiTietHoaDonNhap>();

            //    foreach (DataGridViewRow row in dgvtthdnh.Rows)
            //    {
            //        if (row.Cells["MaSP"].Value != null) // Bỏ qua dòng trắng cuối cùng
            //        {
            //            string maSP = row.Cells["MaSP"].Value?.ToString() ?? string.Empty; // Ensure non-null assignment
            //            ChiTietHoaDonNhap ct = new ChiTietHoaDonNhap
            //            {
            //                MaHDNH = hd.MaHDNH, // Set required property in initializer
            //                MaSP = maSP, // Fixed: always non-null
            //                SoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value),
            //                DonGia = Convert.ToDecimal(row.Cells["GiaNhap"].Value),
            //                ThanhTien = Convert.ToDecimal(row.Cells["ChiPhi"].Value)
            //            };

            //            tongTienCaHoaDon += ct.ThanhTien;
            //            listChiTiet.Add(ct);
            //        }
            //    }

            //    hd.TongTien = tongTienCaHoaDon;

            //    // 3. Gọi BLL để lưu xuống DB (Transaction nằm trong BLL)
            //    string ketQua = _bll.NhapHang(hd, listChiTiet);

            //    MessageBox.Show(ketQua);

            //    if (ketQua.ToLower().Contains("thành công")) // Kiểm tra chuỗi trả về
            //    {
            //        btnclearhdnh.PerformClick(); // Reset form sau khi lưu thành công
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            //}

            if (dgvtthdnh.Rows.Count == 0 || (dgvtthdnh.Rows.Count == 1 && dgvtthdnh.Rows[0].IsNewRow))
            {
                MessageBox.Show("Danh sách trống!");
                return;
            }

            try
            {
                HoaDonNhap hd = new HoaDonNhap
                {
                    MaHDNH = txtmahdnh.Text.Trim(),
                    MaNCC = cbbmncchdnh.SelectedValue?.ToString() ?? "",
                    NgayNhap = dthdnh.Value,
                    TongTien = 0 // Tính sau
                };

                List<ChiTietHoaDonNhap> listChiTiet = new List<ChiTietHoaDonNhap>();
                decimal tongTien = 0;

                foreach (DataGridViewRow row in dgvtthdnh.Rows)
                {
                    if (row.Cells["MaSP"].Value != null)
                    {
                        var ct = new ChiTietHoaDonNhap
                        {
                            MaHDNH = hd.MaHDNH,
                            MaSP = row.Cells["MaSP"].Value.ToString() ?? string.Empty,
                            SoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value),
                            DonGia = Convert.ToDecimal(row.Cells["GiaNhap"].Value),
                            ThanhTien = Convert.ToDecimal(row.Cells["ChiPhi"].Value)
                        };
                        tongTien += ct.ThanhTien;
                        listChiTiet.Add(ct);
                    }
                }
                hd.TongTien = tongTien;

                // --- GỌI BLL ---
                // Lưu ý: Nếu lưu thất bại (do trùng mã), Context trong _bll vẫn có thể đang "nhớ" cái hd này.
                // Nếu lần sau bấm lưu tiếp sẽ bị lỗi "Already tracked".
                string ketQua = _bll.NhapHang(hd, listChiTiet);

                MessageBox.Show(ketQua);

                if (ketQua.ToLower().Contains("thành công"))
                {
                    // Lưu thành công -> Reset sạch sẽ
                    // Cách tốt nhất để tránh lỗi Tracking cho lần nhập tiếp theo là reset luôn BLL
                    // Nhưng tạm thời ta clear inputs
                    btnclearhdnh.PerformClick();
                }
                else
                {
                    // Nếu lỗi, có thể do trùng Mã. Hãy đổi mã khác.
                }
            }
            catch (Exception ex)
            {
                // Bắt lỗi tracking cụ thể để thông báo dễ hiểu hơn
                if (ex.Message.Contains("tracked") || ex.InnerException?.Message.Contains("tracked") == true)
                {
                    MessageBox.Show("Lỗi: Mã hóa đơn này đã được xử lý hoặc bị trùng trong phiên làm việc. Vui lòng nhấn nút 'Làm mới' hoặc đổi Mã Hóa Đơn khác.", "Lỗi Tracking");
                }
                else
                {
                    MessageBox.Show("Lỗi khi lưu: " + ex.Message);
                }
            }
        }

        private void txttimkiemhdnh_TextChanged(object sender, EventArgs e)
        {
            // Code tìm kiếm bạn đã làm tốt, giữ nguyên logic đó
            string keyword = txttimkiemhdnh.Text.ToLower();
            foreach (DataGridViewRow row in dgvtthdnh.Rows)
            {
                if (!row.IsNewRow)
                {
                    string maSP = row.Cells["MaSP"].Value?.ToString()?.ToLower() ?? "";
                    string tenSP = row.Cells["TenSP"].Value?.ToString()?.ToLower() ?? "";
                    row.Visible = maSP.Contains(keyword) || tenSP.Contains(keyword);
                }
            }
        }

        private void dgvtthdnh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0 && dgvtthdnh.Rows[e.RowIndex].Cells["MaSP"].Value != null)
            //{
            //    DataGridViewRow row = dgvtthdnh.Rows[e.RowIndex];

            //    // Khi gán SelectedValue, sự kiện SelectedIndexChanged của Combobox sẽ chạy
            //    // -> Tự động điền Tên SP, Đơn vị, Giá, và cả Số lượng (đã fix ở trên)
            //    string maSP = row.Cells["MaSP"].Value.ToString() ?? string.Empty;
            //    cbbmasphdnh.SelectedValue = maSP;

            //}
            // --- SỬA QUAN TRỌNG: Chặn sự kiện khi đang click Grid ---
            if (e.RowIndex >= 0 && dgvtthdnh.Rows[e.RowIndex].Cells["MaSP"].Value != null)
            {
                try
                {
                    // 1. Bật cờ Binding lên để CHẶN các sự kiện IndexChanged
                    _isBinding = true;

                    DataGridViewRow row = dgvtthdnh.Rows[e.RowIndex];

                    // 2. Đổ dữ liệu vào controls
                    string maSP = row.Cells["MaSP"].Value.ToString() ?? string.Empty;
                    cbbmasphdnh.SelectedValue = maSP; // Cái này sẽ KHÔNG kích hoạt logic reset số lượng nữa

                    // Gán thủ công các trường khác từ Grid
                    txttensphdnh.Text = row.Cells["TenSP"].Value?.ToString();
                    txtdonvihdnh.Text = row.Cells["DonVi"].Value?.ToString();

                    if (row.Cells["GiaNhap"].Value != null)
                        txtgianhaphdnh.Text = Convert.ToDecimal(row.Cells["GiaNhap"].Value).ToString("N0");

                    if (row.Cells["SoLuong"].Value != null)
                        nbrsolghdnh.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value); // Lấy chính xác số lượng từ dòng đã chọn

                    if (row.Cells["ChiPhi"].Value != null)
                        txtchiphihdnh.Text = Convert.ToDecimal(row.Cells["ChiPhi"].Value).ToString("N0");

                }
                finally
                {
                    // 3. Tắt cờ Binding để trở lại bình thường
                    _isBinding = false;
                }
            }
        }

        private void ResetProductInput()
        {
            txttensphdnh.Clear();
            txtdonvihdnh.Clear();
            txtgianhaphdnh.Clear();
            txtchiphihdnh.Text = "0";
            nbrsolghdnh.Value = 0;
        }

        private void ClearInputs()
        {
            txtmahdnh.Clear();
            cbbmncchdnh.SelectedIndex = -1;
            txttncchdnh.Clear();
            cbbmasphdnh.SelectedIndex = -1;
            ResetProductInput();
            dthdnh.Value = DateTime.Now;
        }

        private void CalculateTotalInvoice()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvtthdnh.Rows)
            {
                if (row.Cells["ChiPhi"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["ChiPhi"].Value);
                }
            }
            // Giả sử bạn có một TextBox hoặc Label để hiển thị tổng tiền
            // txtTongTienHoaDon.Text = total.ToString("N0");
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
