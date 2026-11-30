# _31241025045_LeDiemQuynh — Ứng dụng Web Cửa hàng Trực tuyến (ASP.NET Core MVC)

* **Sinh viên thực hiện:** Lê Diễm Quỳnh
* **MSSV:** 31241025045
* **Nền tảng:** .NET 10 (ASP.NET Core MVC), Entity Framework Core, MS SQL Server
* **Website triển khai (Somee): http://uehptud.somee.com/

---

## 1. Giới thiệu và Mục tiêu dự án

Dự án **`_31241025045_LeDiemQuynh`** được xây dựng nhằm thực hành phát triển ứng dụng web theo mô hình **MVC (Model – View – Controller)** với **ASP.NET Core**, kết nối cơ sở dữ liệu quan hệ **MS SQL Server** (`PTUD_31241025045`), tích hợp xác thực người dùng, quản lý danh mục/sản phẩm, lưu trữ và hiển thị hình ảnh, giỏ hàng bằng `Session`, đặt hàng (`Checkout`) và gửi email xác nhận đơn hàng.

---

## 2. Công nghệ sử dụng

* **Framework & Ngôn ngữ:** .NET SDK 10 (`net10.0`), ASP.NET Core MVC, C#, Razor Views, Bootstrap/CSS
* **Cơ sở dữ liệu & ORM:** Microsoft SQL Server (`PTUD_31241025045` trên Somee), Entity Framework Core (Code First & Migrations)
* **Xác thực & Quản lý trạng thái:** ASP.NET Core Identity, Session (`Newtonsoft.Json` / `SessionExtensions`)
* **Gửi thông báo:** SMTP Gmail (sử dụng Mật khẩu ứng dụng / App Password)
* **Công cụ phát triển & triển khai:** Visual Studio Code, PowerShell Terminal, SQL Server Management Studio (SSMS), Somee Hosting, GitHub

---

## 3. Các chức năng chính

1. **Đăng ký và xác thực tài khoản (Identity):** Tạo tài khoản người dùng mới, xác nhận tài khoản và lưu trữ thông tin người dùng vào bảng `dbo.AspNetUsers`.
2. **Quản lý thể loại và sản phẩm/phim (CRUD):** Thêm, sửa, xem chi tiết và xóa thể loại (`Genres`) cùng sản phẩm/phim (`Movies`) với các quy tắc kiểm tra dữ liệu (ngày phát hành, thể loại hợp lệ, mức giá, xếp hạng) và tuyến đường mặc định điều hướng về trang danh sách.
3. **Upload và hiển thị hình ảnh:** Tải ảnh sản phẩm/phim lên thư mục `wwwroot/images` với tên tệp duy nhất, tự động dùng ảnh dự phòng `/images/no-image.jpg` khi chưa chọn ảnh và hiển thị dạng lưới kèm nút **Mua**.
4. **Giỏ hàng bằng Session:** Thêm sản phẩm vào giỏ, xem chi tiết số lượng/thành tiền/tổng tiền, xóa sản phẩm khỏi giỏ và theo dõi tóm tắt giỏ hàng trên thanh điều hướng.
5. **Đặt hàng (Checkout) và gửi email xác nhận:** Nhập thông tin giao hàng, lưu hóa đơn (`HoaDon`), chi tiết hóa đơn (`ChiTietHoaDon`) và thông tin giao hàng vào cơ sở dữ liệu, làm rỗng giỏ hàng trong `Session` và gửi email xác nhận đơn hàng qua SMTP.
6. **Đóng gói và triển khai:** Xuất bản phát hành bằng `dotnet publish -c Release -o ./publish` và triển khai lên Somee (`http://uehptudwmssv.somee.com`).

---

## 4. Cấu trúc thư mục (`ASP-CORE/`)

```text
ASP-CORE/
├── README.md                              
├── SourceCode/                           
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── Data/
│   ├── Migrations/
│   ├── Extension/
│   ├── validation/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.example.json           # File cấu hình mẫu (không chứa mật khẩu thật)
│   └── 31241025045_LeDiemQuynh.csproj
├── Report/
│   └── BaiTap_CaNhan_ASP_CORE_LMS.docx    
└── images/                                
