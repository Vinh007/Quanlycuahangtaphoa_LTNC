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
    public class HoaDonBan
    {
        [Key]
        [StringLength(20)]
        public required string MaHDB { get; set; }

        public DateTime NgayBan { get; set; }

        [StringLength(20)]
        public required string MaKH { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }

        public decimal TongTien { get; set; }

        // Một hóa đơn bán có nhiều chi tiết
        public virtual ICollection<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; } = new List<ChiTietHoaDonBan>();
    }
}
