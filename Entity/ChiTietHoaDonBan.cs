using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class ChiTietHoaDonBan
    {
        [Key]
        public int ID { get; set; } 

        [StringLength(20)]
        public required string MaHDB { get; set; }

        [ForeignKey("MaHDB")]
        public virtual HoaDonBan? HoaDonBan { get; set; }

        [StringLength(20)]
        public required string MaSP { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? SanPham { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; } // Giá bán
        public decimal ThanhTien { get; set; }
    }
}
