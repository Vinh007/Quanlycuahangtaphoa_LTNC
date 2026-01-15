using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using Entity;
using Excel = Microsoft.Office.Interop.Excel;

namespace GUI
{
    public partial class Thong_ke : Form
    {
        private ThongKeBLL _bll = new ThongKeBLL();
        public Thong_ke()
        {
            InitializeComponent();
            ConfigGridView();
        }

        private void ConfigGridView()
        {
            dgvthongke.AutoGenerateColumns = false;
            dgvthongke.Columns.Clear();

            // Map với các thuộc tính trong class BaoCaoDoanhThu
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = "MaSP" });
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Sản Phẩm", DataPropertyName = "TenSP", Width = 200 });
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SL Đã Bán", DataPropertyName = "SoLuongDaBan" });
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn Giá", DataPropertyName = "GiaBan", DefaultCellStyle = { Format = "N0" } }); // Format số đẹp
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Doanh Thu", DataPropertyName = "TongTien", DefaultCellStyle = { Format = "N0" }, Width = 150 });
            dgvthongke.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày Thống Kê", DataPropertyName = "NgayThongKe", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }, Width = 120 });
        }
        private void Thong_ke_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Gọi BLL để lấy dữ liệu đã tính toán
                List<BaoCaoDoanhThu> listBaoCao = _bll.GetThongKeDoanhThu();
                dgvthongke.DataSource = listBaoCao;

                // Tính tổng doanh thu cả cửa hàng (Option thêm cho đẹp)
                decimal tongDoanhThuCuaHang = 0;
                foreach (var item in listBaoCao)
                {
                    tongDoanhThuCuaHang += item.TongTien;
                }
                // Nếu form bạn có label hiển thị tổng, gán vào đây: 
                // lblTongDoanhThu.Text = tongDoanhThuCuaHang.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- NÚT LƯU ---
        private void btnluuthongke_Click(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Đã cập nhật số liệu mới nhất!");
        }

        // --- NÚT XUẤT EXCEL ---
        private void btnexcel_Click(object sender, EventArgs e)
        {
            if (dgvthongke.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            try
            {
                // 1. Khởi tạo Excel
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true; // Hiển thị Excel lên

                // 2. Tạo Workbook và Sheet mới
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                worksheet.Name = "Thống Kê Doanh Thu";

                // 3. Viết tiêu đề cột 
                for (int i = 0; i < dgvthongke.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvthongke.Columns[i].HeaderText;
               
                    Excel.Range cell = worksheet.Cells[1, i + 1];
                    cell.Font.Bold = true;
                }

                // 4. Viết dữ liệu từ Grid xuống Excel
                for (int i = 0; i < dgvthongke.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvthongke.Columns.Count; j++)
                    {
                        
                        var value = dgvthongke.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 2, j + 1] = value != null ? value.ToString() : "";
                    }
                }

                // 5. Tự động giãn cột 
                worksheet.Columns.AutoFit();

                MessageBox.Show("Xuất dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
    }
    
}
