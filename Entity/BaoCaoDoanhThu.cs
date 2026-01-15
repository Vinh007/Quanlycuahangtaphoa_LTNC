using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class BaoCaoDoanhThu
    {
        public required string MaSP { get; set; }
        public required string TenSP { get; set; }
        public int SoLuongDaBan { get; set; }
        public decimal GiaBan { get; set; } // Giá hiện tại
        public decimal TongTien { get; set; } // Tổng doanh thu từ sp này
        public DateTime NgayThongKe { get; set; } // Ngày thống kê
    }
}
