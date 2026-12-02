# QL Shop Giày Dép

Ứng dụng desktop quản lý cửa hàng giày dép (bán hàng tại quầy, quản lý sản phẩm, kho, khuyến mãi, nhân viên và báo cáo), xây dựng bằng **C# Windows Forms** theo mô hình **3 lớp**. Đây là đồ án nhóm môn lập trình Windows.

> **Phần việc của tôi trong nhóm:** hoàn thiện giao diện admin; quản lý nhân viên (thêm/sửa/xóa, tìm kiếm theo tên, báo cáo lương); quản lý khuyến mãi (tìm kiếm, thêm/sửa/xóa); thống kê doanh thu (tìm kiếm theo ngày, tên khách hàng, mã hóa đơn; xuất file CSV; hiển thị đồ thị).

## Ảnh chụp màn hình

![Màn hình 1](docs/screenshots/image1.png)

![Màn hình 2](docs/screenshots/image2.png)

![Màn hình 3](docs/screenshots/image3.png)

![Màn hình 4](docs/screenshots/image4.png)

## Chức năng

- Đăng nhập, phân quyền quản lý / nhân viên
- Bán hàng tại quầy (POS), chọn khách hàng, áp dụng voucher, in hóa đơn
- Quản lý sản phẩm, danh mục (loại, thương hiệu, màu, kích thước)
- Quản lý kho
- Quản lý khuyến mãi
- Quản lý nhân viên, báo cáo lương
- Thống kê doanh thu (tìm kiếm, xuất CSV, biểu đồ) và báo cáo in ấn (ReportViewer, RDLC)

## Công nghệ

| Thành phần | Chi tiết |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms, .NET Framework 4.7.2 |
| Cơ sở dữ liệu | Microsoft SQL Server (Express), truy cập bằng `System.Data.SqlClient` |
| Báo cáo | Microsoft ReportViewer (RDLC) |
| Kiến trúc | 3 lớp: GUI, BUS, DAO, DTO |

## Cấu trúc thư mục

```
QLShopGiayDep/
├── database/
│   └── Nhom02_Data.sql        Script tạo CSDL, bảng và dữ liệu mẫu
├── docs/                      Tài liệu, slide báo cáo
└── src/QuanLyShopBanGiayDep/
    ├── QLShopGiayDep_GUI/     Giao diện (Windows Forms)
    ├── QLShopGiayDep_BUS/     Xử lý nghiệp vụ
    ├── QLShopGiayDep_DAO/     Truy cập dữ liệu
    └── QLShopGiayDep_DTO/     Đối tượng truyền dữ liệu
```

## Cài đặt và chạy

**Yêu cầu**

- Windows, Visual Studio 2022 (từ bản 17.13 trở lên để mở được file solution `.slnx`; nếu dùng bản cũ hơn, mở lần lượt các file `.csproj`)
- Workload ".NET desktop development"
- SQL Server Express và SQL Server Management Studio (SSMS)

**Các bước**

1. Clone repo:
   ```powershell
   git clone https://github.com/dhtphuc0912-hub/QLShopGiayDep.git
   ```
2. Mở SSMS, kết nối vào SQL Server của bạn, mở file `database/Nhom02_Data.sql` và bấm Execute. Script sẽ tạo database `QuanLyShopGiay` cùng dữ liệu mẫu.
3. Sửa chuỗi kết nối cho khớp với tên SQL Server trên máy bạn, trong file `src/QuanLyShopBanGiayDep/QLShopGiayDep_GUI/App.config`, mục `connectionStrings`, khóa `QuanLyShopGiay`. Mặc định đang là `Data Source=.\SQLEXPRESS01`. Nhiều máy dùng `.\SQLEXPRESS`.
   `src/QuanLyShopBanGiayDep/QLShopGiayDep_DAO/DataProvider.cs`, biến `strChuoiKetNoi`.
   Mặc định đang là `Data Source=.\SQLEXPRESS01`. Nhiều máy dùng `.\SQLEXPRESS`.
4. Mở `src/QuanLyShopBanGiayDep/QuanLyShopBanGiayDep.slnx` bằng Visual Studio. Lần đầu, Visual Studio sẽ tự tải lại các gói NuGet (ReportViewer, SqlServer.Types).
5. Đặt `QLShopGiayDep_GUI` làm Startup Project, rồi bấm Start (F5).

## Tài khoản demo

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Quản lý |
| `quynhpt` | `123456` | Nhân viên |

Đây chỉ là tài khoản dùng thử. Mật khẩu trong CSDL đang lưu dạng văn bản thường, chưa mã hóa. Đây là hạn chế đã biết của đồ án; hướng cải thiện là băm mật khẩu (ví dụ SHA-256 kèm salt hoặc BCrypt).

## Hạn chế và hướng phát triển

- Mật khẩu chưa được băm
- Ảnh sản phẩm lưu theo tên file trong thư mục `DuLieu`, chưa có chức năng tải ảnh lên từ ứng dụng

## Tác giả

Đồ án nhóm, Cao Thắng. Thành viên: Phúc, Nhật, Huy, Quỳnh
