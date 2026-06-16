# Grocery Store Management System - QLCHTH

Ứng dụng quản lý cửa hàng tạp hóa được phát triển bằng C#, Windows Forms, Entity Framework và SQL Server.

## Mô tả dự án

Hệ thống hỗ trợ quản lý hoạt động kinh doanh của cửa hàng tạp hóa, bao gồm:

* Quản lý sản phẩm
* Quản lý khách hàng
* Quản lý nhà cung cấp
* Quản lý hóa đơn nhập hàng
* Quản lý hóa đơn bán hàng
* Quản lý tồn kho
* Thống kê doanh thu
* Xuất báo cáo Excel

## Công nghệ sử dụng

* C#
* .NET Framework
* Windows Forms
* Entity Framework Code First
* SQL Server
* EPPlus (Xuất Excel)
* Git & GitHub

## Kiến trúc hệ thống

Dự án được xây dựng theo mô hình 3-Layer Architecture:

* GUI (Presentation Layer)
* BLL (Business Logic Layer)
* DAL (Data Access Layer)
* Entity Layer

## Chức năng chính

### Quản lý sản phẩm

* Thêm, sửa, xóa sản phẩm
* Quản lý giá nhập, giá bán
* Theo dõi số lượng tồn kho

### Quản lý khách hàng

* Lưu thông tin khách hàng
* Theo dõi lịch sử mua hàng

### Quản lý nhà cung cấp

* Quản lý thông tin nhà cung cấp
* Hỗ trợ nhập hàng

### Quản lý bán hàng

* Lập hóa đơn bán
* Tính tổng tiền tự động
* Kiểm tra tồn kho trước khi bán
* Cập nhật tồn kho sau khi bán

### Quản lý nhập hàng

* Tạo hóa đơn nhập
* Cập nhật tồn kho tự động

### Thống kê

* Thống kê doanh thu
* Thống kê lợi nhuận
* Xuất báo cáo Excel

## Cơ sở dữ liệu

Các bảng chính:

* Products
* Customers
* Suppliers
* SalesInvoices
* SalesInvoiceDetails
* PurchaseInvoices
* PurchaseInvoiceDetails

## Cài đặt và chạy dự án

### Yêu cầu

* Visual Studio 2022
* SQL Server
* .NET Framework

### Các bước

1. Clone repository

```bash
git clone https://github.com/yourname/grocery-store-management.git
```

2. Cấu hình chuỗi kết nối SQL Server

3. Chạy Migration

4. Build và Run dự án

## Kết quả đạt được

* Thiết kế cơ sở dữ liệu bằng Entity Framework Code First
* Áp dụng mô hình 3 tầng trong phát triển phần mềm
* Xây dựng hệ thống quản lý hoàn chỉnh cho cửa hàng tạp hóa
* Thực hành lập trình hướng đối tượng (OOP)
* Thực hành quản lý mã nguồn bằng Git

## Tác giả

Bùi Xuân Vinh
