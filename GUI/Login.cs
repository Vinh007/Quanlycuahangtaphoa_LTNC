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
    public partial class Login : Form
    {
       
        public Login()
        {
            InitializeComponent();
            // UX: Khi bấm Enter thì kích hoạt nút Đăng nhập luôn
            this.AcceptButton = btndangnhap;
            // UX: Khi bấm ESC thì kích hoạt nút Thoát
            this.CancelButton = btnthoat;
            // UX: Đảm bảo mật khẩu được che (nếu quên chỉnh trong Design)
            txtmatkhau.UseSystemPasswordChar = true;
            // UX: Khi bấm ESC thì kích hoạt nút Thoát
            // Lưu ý: Khi bấm ESC nó sẽ gọi hàm btnthoat_Click (tức là cũng sẽ hỏi xác nhận)
            btnthoat.DialogResult = DialogResult.None;
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            // Chỉ hỏi khi bấm nút Thoát (hoặc bấm ESC)
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // Quan trọng: Gán Cancel để Program.cs biết là người dùng hủy/thoát
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            // Kiểm tra rỗng
            if (string.IsNullOrEmpty(txttaikhoan.Text) || string.IsNullOrEmpty(txtmatkhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txttaikhoan.Focus();
                return;
            }

            // --- LOGIC KIỂM TRA ---
            if (txttaikhoan.Text == "admin" && txtmatkhau.Text == "123")
            {
                MessageBox.Show("Đăng nhập thành công!\nChào mừng quản trị viên: Xuan Vinh.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Quan trọng: Báo OK để Program.cs mở trang chủ
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi đăng nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtmatkhau.Clear();
                txttaikhoan.Clear();
                txttaikhoan.Focus();
            }
        }

        private void txttaikhoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
