using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel;
using DAL;
using Entity;

namespace BLL
{
    public class BanHangBLL
    {
        private AppDbContext _context = new AppDbContext();

        // Lấy danh sách khách hàng để đổ vào ComboBox
        public List<KhachHang> GetKhachHangs()
        {
            return _context.KhachHangs.ToList();
        }

        // Lấy danh sách sản phẩm để chọn mua
        public List<SanPham> GetSanPhams()
        {
            return _context.SanPhams.ToList();
        }

        // LƯU HÓA ĐƠN VÀ TRỪ KHO
        public string ThanhToanHoaDon(HoaDonBan hd, List<ChiTietHoaDonBan> listChiTiet)
        {
            using (var context = new AppDbContext())
            {
                using (var transaction = context.Database.BeginTransaction()) // Bắt đầu giao dịch
                {
                    try
                    {
                        // 1. Lưu Hóa Đơn (Header)
                        context.HoaDonBans.Add(hd);
                        context.SaveChanges();

                        // 2. Lưu Chi Tiết 
                        foreach (var item in listChiTiet)
                        {
                            // Gán lại MaHDB cho chi tiết
                            item.MaHDB = hd.MaHDB;
                            context.ChiTietHoaDonBans.Add(item);

                            // 3. Trừ tồn kho 
                            // var sp = context.SanPhams.Find(item.MaSP);
                            // sp.SoLuongTon -= item.SoLuong;
                        }
                        context.SaveChanges();

                        // 4. Chốt giao dịch
                        transaction.Commit(); 
                        return "Thanh toán thành công!";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return "Lỗi thanh toán: " + ex.Message;
                    }
                }
            }
        }

    }
}
