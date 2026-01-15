using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ThongKeBLL
    {
        private AppDbContext _context = new AppDbContext();

        // 1. Tính Tổng Doanh Thu (Từ bảng Hóa Đơn Bán hoặc Chi Tiết Bán)
        // Công thức: Tổng (Giá bán * Số lượng bán)
        public decimal TinhTongDoanhThu()
        {
            try
            {
                // Giả sử bảng ChiTietHoaDonBan có: SoLuong, ThanhTien
                // Nếu chưa có bảng thì tạm thời trả về 0 để không lỗi code
                if (!_context.ChiTietHoaDonBans.Any()) return 0;

                return _context.ChiTietHoaDonBans.Sum(x => x.ThanhTien);
            }
            catch
            {
                return 0; // Trả về 0 nếu lỗi hoặc chưa có dữ liệu
            }
        }

        // 2. Tính Tổng Chi Phí Nhập (Từ bảng Hóa Đơn Nhập)
        // Dùng để tính lợi nhuận
        public decimal TinhTongChiPhiNhap()
        {
            try
            {
                if (!_context.ChiTietHoaDonNhaps.Any()) return 0;

                return _context.ChiTietHoaDonNhaps.Sum(x => x.ThanhTien);
            }
            catch
            {
                return 0;
            }
        }

        // 3. Tính Lợi Nhuận
        // Công thức: Doanh thu - Chi phí nhập
        public decimal TinhLoiNhuan()
        {
            decimal doanhThu = TinhTongDoanhThu();
            decimal chiPhi = TinhTongChiPhiNhap();
            return doanhThu - chiPhi;
        }

        // 4. Lấy bảng báo cáo chi tiết theo sản phẩm
        public List<BaoCaoDoanhThu> GetThongKeDoanhThu()
        {
            // Logic: Group by Sản phẩm để xem mỗi sp bán được bao nhiêu
            var query = from ct in _context.ChiTietHoaDonBans
                        join sp in _context.SanPhams on ct.MaSP equals sp.MaSP
                        // Gom nhóm theo Mã SP
                        group ct by new { sp.MaSP, sp.TenSP, sp.GiaBan } into g
                        select new BaoCaoDoanhThu
                        {
                            MaSP = g.Key.MaSP,
                            TenSP = g.Key.TenSP,
                            GiaBan = g.Key.GiaBan, // Giá niêm yết hiện tại

                            // Cộng dồn số lượng đã bán
                            SoLuongDaBan = g.Sum(x => x.SoLuong),

                            // Cộng dồn tổng tiền thu được
                            // (Lưu ý: x.ThanhTien phải có trong Entity ChiTietHoaDonBan)
                            TongTien = g.Sum(x => x.ThanhTien)
                        };

            return query.ToList();
        }
    }
}
