using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class ChiTietHoaDonNhap
    {
        [Key]
        public int ID { get; set; } // Khóa chính tự tăng

        [StringLength(20)]
        public required string MaHDNH { get; set; }

        [ForeignKey("MaHDNH")]
        public virtual HoaDonNhap? HoaDonNhap { get; set; }

        [StringLength(20)]
        public required string MaSP { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? SanPham { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; } // Giá nhập tại thời điểm đó
        public decimal ThanhTien { get; set; }
    }
}
