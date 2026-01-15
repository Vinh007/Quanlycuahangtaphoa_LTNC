using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class HoaDonNhap
    {
        [Key]
        [StringLength(20)]
        public required string MaHDNH { get; set; }

        public DateTime NgayNhap { get; set; }

        [StringLength(20)]
        public required string MaNCC { get; set; }

        [ForeignKey("MaNCC")] // Liên kết khóa ngoại
        public virtual NhaCungCap? NhaCungCap { get; set; }

        public decimal TongTien { get; set; } // Tổng tiền hóa đơn

        // Một hóa đơn nhập có nhiều chi tiết
        public virtual ICollection<ChiTietHoaDonNhap> ChiTietHoaDonNhaps { get; set; } = new List<ChiTietHoaDonNhap>();
    }
}
