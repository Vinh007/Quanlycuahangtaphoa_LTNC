using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Entity
{
    public class SanPham
    {
        [Key]
        [StringLength(20)]
        public required string MaSP { get; set; } // Mã SP là khóa chính

        [Required]
        [StringLength(100)]
        public required string TenSP { get; set; }

        [StringLength(20)]
        public required string DonVi { get; set; } // Thùng, Cái, Chai...

        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }

        public int SoLuong { get; set; } // Số lượng tồn kho
        public int ToiThieu { get; set; } // Mức cảnh báo tối thiểu

        // Navigation properties (Quan hệ)
        public virtual ICollection<ChiTietHoaDonNhap> ChiTietHoaDonNhaps { get; set; } = new List<ChiTietHoaDonNhap>();
        public virtual ICollection<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; } = new List<ChiTietHoaDonBan>();
    }
}
