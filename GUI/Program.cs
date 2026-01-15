namespace GUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool isLogout = false;

            do
            {
                // --- BƯỚC 1: HIỆN LOGIN ---
                Login frmLogin = new Login();

                // Form Login hiện lên. 
                // Code sẽ DỪNG ở dòng này cho đến khi form Login đóng lại.
                DialogResult result = frmLogin.ShowDialog();

                // Nếu người dùng bấm nút Thoát hoặc bấm X (không phải Login thành công)
                if (result != DialogResult.OK)
                {
                    return; // Kết thúc chương trình ngay lập tức
                    
                }

                // --- BƯỚC 2: HIỆN TRANG CHỦ (Nếu Login OK) ---
                trangchu frmTrangChu = new trangchu();
                Application.Run(frmTrangChu);

                // --- BƯỚC 3: KIỂM TRA ĐĂNG XUẤT ---
                // Sau khi Application.Run kết thúc (tức là form Trang chủ đã đóng)
                // Ta kiểm tra xem user đóng vì muốn thoát hay muốn đăng xuất
                isLogout = frmTrangChu.IsLogout;

            } while (isLogout); // Nếu True => Vòng lặp chạy lại => Hiện Login
        }

    }
    
}