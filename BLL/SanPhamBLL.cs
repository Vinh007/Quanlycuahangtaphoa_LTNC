using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SanPhamBLL
    {
        private AppDbContext _context = new AppDbContext();

        // 1. Lấy danh sách sản phẩm
        public List<SanPham> GetSanPhams()
        {
            // Dùng AsNoTracking để dữ liệu không bị cache cứng, dễ update
            return _context.SanPhams.ToList();
        }

        // 2. HÀM ĐỒNG BỘ DỮ LIỆU (QUAN TRỌNG)
        // Logic: Xóa các mã đã bị xóa trên Client -> Cập nhật hoặc Thêm mới danh sách hiện tại
        public string SyncData(List<SanPham> listCurrent, List<string> listDeletedIDs)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // A. Xử lý xóa (Dựa trên danh sách ID đã bấm nút Xóa ở Client)
                    if (listDeletedIDs.Count > 0)
                    {
                        var itemsToDelete = _context.SanPhams
                                            .Where(x => listDeletedIDs.Contains(x.MaSP)).ToList();
                        _context.SanPhams.RemoveRange(itemsToDelete);
                    }

                    // B. Xử lý Thêm mới hoặc Cập nhật (Upsert)
                    foreach (var item in listCurrent)
                    {
                        var existItem = _context.SanPhams.Find(item.MaSP);
                        if (existItem != null)
                        {
                            // --- CẬP NHẬT (Nếu đã có) ---
                            existItem.TenSP = item.TenSP;
                            existItem.DonVi = item.DonVi;
                            existItem.SoLuong = item.SoLuong;
                            existItem.GiaBan = item.GiaBan; // Giá bán
                            existItem.GiaNhap = item.GiaNhap;
                            existItem.ToiThieu = item.ToiThieu; // Cập nhật mức tối thiểu
                        }
                        else
                        {
                            // --- THÊM MỚI (Nếu chưa có) ---
                            _context.SanPhams.Add(item);
                        }
                    }

                    _context.SaveChanges();
                    transaction.Commit();
                    return "Đồng bộ dữ liệu thành công!";
                }
                catch (System.Exception ex)
                {
                    transaction.Rollback();
                    return "Lỗi đồng bộ: " + ex.Message;
                }
            }
        }
    }
}
