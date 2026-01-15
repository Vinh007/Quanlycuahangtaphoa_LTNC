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
    public partial class trangchu : Form
    {
        // Khai báo biến kiểm tra đăng xuất (Dùng cho Program.cs)
        public bool IsLogout { get; private set; } = false;

        // Khai báo BLL
        private ThongKeBLL _bll = new ThongKeBLL();
        public trangchu()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                IsLogout = true; // Bật cờ đăng xuất
                this.Close();    // Đóng form trang chủ -> Quay về vòng lặp ở Program.cs
            }
        }

        private void grbchucnang_Enter(object sender, EventArgs e)
        {

        }

        private void btnthongke_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Thong_ke());
        }

        private void btnqlhdb_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Sales_Invoice());
        }

        private void trangchu_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Gọi BLL lấy số liệu
                decimal doanhThu = _bll.TinhTongDoanhThu();
                decimal loiNhuan = _bll.TinhLoiNhuan();

                // Hiển thị lên TextBox (Format tiền tệ VNĐ)
                txtdoanhthu.Text = doanhThu.ToString("N0") + " VNĐ";
                txtloinhuan.Text = loiNhuan.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message);
            }
        }

        private void OpenChildForm(Form childForm)
        {
            this.Hide(); // 1. Ẩn form trang chủ
            childForm.ShowDialog(); // 2. Hiện form con (Chế độ Dialog - bắt buộc xử lý xong mới về)

            // 3. Khi form con đóng lại (this.Close() bên form con), code sẽ chạy tiếp dòng dưới
            this.Show(); // 4. Hiện lại form trang chủ

            // 5. Cập nhật lại số liệu Dashboard (vì có thể vừa bán/nhập hàng xong)
            LoadDashboardData();
        }

        private void btnqlnk_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Products());
        }

        private void btnqlkhoh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new inventory_management());
        }

        private void btnqlkh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Customers());
        }

        private void btnqlncc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Suppliers());
        }

        private void btnqlhdn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Purchase_Invoice());
        }

        private void trangchu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsLogout == false) // Nếu không phải do bấm nút đăng xuất
            {
                DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No)
                {
                    e.Cancel = true; // Hủy lệnh đóng form
                }
                // Nếu Yes thì Form đóng -> IsLogout vẫn là false -> Program.cs sẽ thoát vòng lặp -> Tắt app.
            }
        }
    }
}
