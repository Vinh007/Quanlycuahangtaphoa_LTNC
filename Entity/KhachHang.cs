using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class KhachHang
    {
        [Key]
        [StringLength(20)]
        public required string MaKH { get; set; }

        [Required]
        [StringLength(100)]
        public required string TenKH { get; set; }

        [StringLength(15)]
        public required string SDT { get; set; }

        [StringLength(200)]
        public required string DiaChi { get; set; }
    }
}
