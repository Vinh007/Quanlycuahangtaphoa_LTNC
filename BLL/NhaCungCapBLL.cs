using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class NhaCungCapBLL
    {
        private AppDbContext _context = new AppDbContext();

        // 1. Lấy danh sách NCC
        public List<NhaCungCap> GetNhaCungCaps()
        {
            return _context.NhaCungCaps.ToList();
        }

        // 2. Thêm NCC
        public string ThemNhaCungCap(NhaCungCap ncc)
        {
            // Kiểm tra trùng mã
            if (_context.NhaCungCaps.Any(x => x.MaNCC == ncc.MaNCC))
            {
                return "Mã nhà cung cấp đã tồn tại!";
            }

            _context.NhaCungCaps.Add(ncc);
            _context.SaveChanges();
            return "Thêm thành công";
        }

        // 3. Sửa NCC
        public string SuaNhaCungCap(NhaCungCap ncc)
        {
            var nccCu = _context.NhaCungCaps.Find(ncc.MaNCC);
            if (nccCu == null) return "Không tìm thấy nhà cung cấp!";

            nccCu.TenNCC = ncc.TenNCC;
            nccCu.SDT = ncc.SDT;
            nccCu.Email = ncc.Email;
            nccCu.DiaChi = ncc.DiaChi;

            _context.SaveChanges();
            return "Sửa thành công";
        }

        // 4. Xóa NCC
        public string XoaNhaCungCap(string maNCC)
        {
            var ncc = _context.NhaCungCaps.Find(maNCC);
            if (ncc == null) return "Nhà cung cấp không tồn tại!";

            // -- QUAN TRỌNG: Kiểm tra ràng buộc dữ liệu --
            // Nếu NCC này đã từng cung cấp hàng (có trong bảng Hóa Đơn Nhập) thì không được xóa.
            // (Giả sử bạn có bảng HoaDonNhaps, nếu chưa có thì có thể bỏ qua dòng if này tạm thời)
            if (_context.HoaDonNhaps.Any(x => x.MaNCC == maNCC))
            {
                return "Nhà cung cấp này đã có dữ liệu nhập hàng, không thể xóa!";
            }

            _context.NhaCungCaps.Remove(ncc);
            _context.SaveChanges();
            return "Xóa thành công";
        }
    }
}

