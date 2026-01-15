using DAL;
using Entity; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class NhapHangBLL
    {
            //private AppDbContext _context = new AppDbContext();

            // Lấy danh sách Nhà cung cấp
            public List<NhaCungCap> GetNhaCungCaps()
            {
            //return _context.NhaCungCaps.ToList();
            using (var db = new AppDbContext()) // Dùng using để mở và đóng kết nối ngay
                {
                return db.NhaCungCaps.ToList();
                }
            }

            // Lấy danh sách Sản phẩm
            public List<SanPham> GetSanPhams()
            {
            //return _context.SanPhams.ToList();
            using (var db = new AppDbContext())
                {
                return db.SanPhams.ToList();
                }
            }

            // --- HÀM QUAN TRỌNG: LƯU HÓA ĐƠN NHẬP (TRANSACTION) ---
            public string NhapHang(HoaDonNhap hd, List<ChiTietHoaDonNhap> listCT)
            {
            //    using (var transaction = _context.Database.BeginTransaction())
            //    {
            //        try
            //        {
            //            // 1. Lưu Hóa Đơn Nhập (Header)
            //            _context.HoaDonNhaps.Add(hd);
            //            _context.SaveChanges();

            //            // 2. Lưu Chi Tiết & Cập nhật Tồn Kho
            //            foreach (var item in listCT)
            //            {
            //                item.MaHDNH = hd.MaHDNH; // Gán mã hóa đơn vừa tạo
            //                _context.ChiTietHoaDonNhaps.Add(item);

            //                // 3. Tăng số lượng tồn kho của sản phẩm
            //                var sp = _context.SanPhams.Find(item.MaSP);
            //                if (sp != null)
            //                {
            //                    sp.SoLuong += item.SoLuong; // Cộng dồn số lượng
            //                }
            //            }
            //            _context.SaveChanges();

            //            // 4. Chốt giao dịch
            //            transaction.Commit();
            //            return "Nhập hàng thành công! Đã cập nhật kho.";
            //        }
            //        catch (Exception ex)
            //        {
            //            transaction.Rollback(); // Hoàn tác nếu lỗi
            //            return "Lỗi nhập hàng: " + ex.Message;
            //        }
            //    }

            // Khởi tạo context mới tinh cho mỗi lần Nhập Hàng
            using (var db = new AppDbContext())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Lưu Hóa Đơn Nhập (Header)
                        // Đảm bảo ID là 0 để EF biết đây là thêm mới
                        hd.MaHDNH = string.Empty;
                        db.HoaDonNhaps.Add(hd);
                        db.SaveChanges(); // Lúc này hd.MaHDNH sẽ được DB sinh ra (ví dụ: 15)

                        // 2. Lưu Chi Tiết & Cập nhật Tồn Kho
                        foreach (var item in listCT)
                        {
                            item.MaHDNH = hd.MaHDNH; // Gán ID vừa sinh ra cho chi tiết
                            item.ID = 0; // Đảm bảo ID chi tiết cũng là 0

                            db.ChiTietHoaDonNhaps.Add(item);

                            // 3. Tăng số lượng tồn kho
                            // Phải tìm sản phẩm TỪ CONTEXT db NÀY, không dùng biến từ bên ngoài
                            var sp = db.SanPhams.Find(item.MaSP);
                            if (sp != null)
                            {
                                sp.SoLuong += item.SoLuong;
                            }
                        }

                        db.SaveChanges();

                        // 4. Chốt giao dịch
                        transaction.Commit();
                        return "Nhập hàng thành công! Đã cập nhật kho.";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // Vì dùng 'using', db sẽ tự động được giải phóng, 
                        // lần sau bấm nút sẽ là một db hoàn toàn mới -> Hết lỗi Tracking.
                        return "Lỗi nhập hàng: " + ex.Message;
                    }
                }
            }

        }
    }
}
