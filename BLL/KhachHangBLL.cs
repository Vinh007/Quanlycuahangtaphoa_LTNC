using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class KhachHangBLL
    {
        private AppDbContext _context = new AppDbContext();

        // 1. Lấy danh sách khách hàng
        public List<KhachHang> GetKhachHangs()
        {
            return _context.KhachHangs.ToList();
        }

        // 2. Thêm khách hàng mới
        public string ThemKhachHang(KhachHang kh)
        {
            // Kiểm tra trùng mã
            if (_context.KhachHangs.Any(x => x.MaKH == kh.MaKH))
            {
                return "Mã khách hàng này đã tồn tại!";
            }

            _context.KhachHangs.Add(kh);
            _context.SaveChanges();
            return "Thêm thành công"; // Trả về chuỗi để GUI hiển thị
        }

        // 3. Sửa khách hàng
        public string SuaKhachHang(KhachHang kh)
        {
            var khCu = _context.KhachHangs.Find(kh.MaKH);
            if (khCu == null) return "Không tìm thấy khách hàng để sửa!";

            khCu.TenKH = kh.TenKH;
            khCu.SDT = kh.SDT;
            khCu.DiaChi = kh.DiaChi;

            _context.SaveChanges();
            return "Sửa thành công";
        }

        // 4. Xóa khách hàng
        public string XoaKhachHang(string maKH)
        {
            var kh = _context.KhachHangs.Find(maKH);
            if (kh == null) return "Khách hàng không tồn tại!";

            // Kiểm tra ràng buộc: Nếu khách hàng đã mua hàng (có trong Hóa đơn) thì không được xóa
            if (_context.HoaDonBans.Any(x => x.MaKH == maKH))
            {
                return "Khách hàng này đã có lịch sử mua hàng, không thể xóa!";
            }

            _context.KhachHangs.Remove(kh);
            _context.SaveChanges();
            return "Xóa thành công";
        }
    }
}

