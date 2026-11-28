# Quản lý điểm học tập học sinh THCS

Ứng dụng Windows Forms hỗ trợ quản lý lớp học, hồ sơ học sinh, môn học, các đầu điểm, tra cứu điểm và tổng kết xếp loại học kỳ cho học sinh THCS.

Đây là bài tập lớn **Đề 02** của môn **Lập trình hướng sự kiện (IT09.064)**, Trường Đại học Mở Hà Nội.

- Sinh viên: **Dương Việt Hưng**
- Mã sinh viên: **25C1001V4385**
- Phiên bản: **1.1.0**

## Chức năng chính

- Quản lý lớp học theo khối 6–9 và năm học.
- Thêm, sửa, xóa, tìm kiếm và chuyển lớp cho học sinh.
- Thực hiện nghiệp vụ lên lớp cho toàn bộ học sinh của một lớp.
- Quản lý danh mục môn học dùng chung và cấu hình chương trình học riêng theo khối, năm học.
- Quản lý loại điểm và hệ số của từng đầu điểm.
- Nhập, sửa và xóa điểm theo học sinh, môn học, học kỳ, năm học.
- Tra cứu bảng điểm theo lớp, học sinh và môn học.
- Tính điểm trung bình, xếp loại học lực và danh hiệu học kỳ.
- Thống kê số học sinh Giỏi, Khá, Trung bình và Yếu/Kém.
- Chọn và xem ba loại báo cáo: bảng điểm môn học, tổng kết lớp và phiếu kết quả cá nhân.
- Kiểm tra và thay đổi cấu hình kết nối SQL Server.

## Công nghệ sử dụng

| Thành phần | Công nghệ |
| --- | --- |
| Ngôn ngữ | C# |
| Giao diện | Windows Forms, MDI |
| Nền tảng | .NET Framework 4.7.2 |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Truy cập dữ liệu | ADO.NET (`System.Data.SqlClient`) |
| Kiến trúc | GUI – BLL – DAL – DTO |
| Nền tảng build | x64 |
| Báo cáo | SAP Crystal Reports for Visual Studio SP40 x64 |

## Kiến trúc dự án

```text
QL_DiemHocTap/
├── QL_DiemHocTap.slnx              # Solution
├── README.md
└── QL_DiemHocTap/
    ├── GUI/                         # Biểu mẫu và xử lý sự kiện giao diện
    ├── BLL/                         # Kiểm tra dữ liệu và nghiệp vụ
    ├── DAL/                         # Truy cập SQL Server, stored procedure
    ├── DTO/                         # Các đối tượng truyền dữ liệu
    ├── Reports/                     # Lược đồ dữ liệu và mẫu Crystal Report
    ├── Properties/                  # Tài nguyên và thông tin assembly
    ├── App.config                   # Chuỗi kết nối mặc định
    ├── Program.cs                   # Điểm khởi động ứng dụng
    └── QL_DiemHocTap.csproj         # Cấu hình dự án .NET Framework
```

Luồng xử lý chính:

```text
Người dùng → GUI → BLL → DAL → SQL Server
                         ↑
                        DTO
```

- **GUI** tiếp nhận thao tác và hiển thị kết quả.
- **BLL** kiểm tra dữ liệu và thực hiện các quy tắc nghiệp vụ.
- **DAL** gọi stored procedure hoặc câu lệnh SQL có tham số.
- **DTO** đóng gói dữ liệu giữa các tầng.

## Cơ sở dữ liệu

Cơ sở dữ liệu mặc định có tên `QL_DiemTHCS` và gồm các bảng chính:

- `tblNhommonhoc`: nhóm môn học.
- `tblMonhoc`: danh mục môn học dùng chung.
- `tblChuongTrinhHoc`: môn học áp dụng cho từng khối và năm học.
- `tblLophoc`: lớp học và giáo viên chủ nhiệm.
- `tblHocsinh`: hồ sơ học sinh.
- `tblLoaidiem`: loại điểm và hệ số.
- `tblDiem`: các đầu điểm của học sinh.
- `tblHanhKiemXepLoai`: hạnh kiểm, điểm trung bình và kết quả xếp loại.

Các thao tác thêm, sửa, xóa, lên lớp, chuyển lớp và tổng kết chủ yếu được thực hiện qua stored procedure. Những nghiệp vụ cập nhật nhiều bảng sử dụng transaction để giữ dữ liệu nhất quán.

Kịch bản tạo CSDL nằm tại:

```text
../CSDL_QLDiemTHCS.sql
```

> [!WARNING]
> Kịch bản SQL hiện tại xóa các bảng đã tồn tại trước khi tạo lại. Chạy lại kịch bản sẽ làm mất dữ liệu đang có trong `QL_DiemTHCS`. Hãy sao lưu dữ liệu trước khi thực thi trên một CSDL đã sử dụng.

## Yêu cầu môi trường

- Windows 10/11.
- Visual Studio 2026 có workload **.NET desktop development**.
- .NET Framework 4.7.2 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio hoặc công cụ tương đương để chạy kịch bản SQL.
- SAP Crystal Reports runtime for .NET Framework **SP40 x64** để xem, in và xuất báo cáo; bản Developer for Visual Studio chỉ cần khi muốn chỉnh mẫu bằng Designer.

## Cài đặt và chạy chương trình

### 1. Khởi tạo cơ sở dữ liệu

1. Khởi động SQL Server.
2. Mở file `CSDL_QLDiemTHCS.sql` bằng SQL Server Management Studio.
3. Kiểm tra máy chủ đích và bảo đảm có quyền tạo CSDL.
4. Thực thi toàn bộ kịch bản để tạo `QL_DiemTHCS`, stored procedure và dữ liệu mẫu.

### 2. Cấu hình kết nối

Mở `QL_DiemHocTap/App.config` và cập nhật chuỗi kết nối `QL_DiemTHCS` cho phù hợp với máy đang chạy.

Ví dụ sử dụng Windows Authentication:

```xml
<add name="QL_DiemTHCS"
     connectionString="Server=localhost;Database=QL_DiemTHCS;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Ví dụ sử dụng SQL Server Authentication:

```xml
<add name="QL_DiemTHCS"
     connectionString="Server=localhost,1433;Database=QL_DiemTHCS;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Không đưa tài khoản hoặc mật khẩu thật vào repository công khai.

### 3. Biên dịch và chạy

1. Mở `QL_DiemHocTap.slnx` bằng Visual Studio.
2. Chọn **Build → Build Solution**.
3. Nhấn `F5` để chạy có gỡ lỗi hoặc `Ctrl+F5` để chạy không gỡ lỗi.
4. Khi khởi động, chương trình tự kiểm tra kết nối CSDL.
5. Nếu kết nối thất bại, mở **Hệ thống → Kết nối CSDL** để kiểm tra cấu hình.

### 4. Cài Crystal Reports SP40 x64

1. Cài **SAP Crystal Reports runtime engine for .NET Framework (64-bit) SP40** để chạy báo cáo.
2. Nếu cần thiết kế `.rpt` trực tiếp trong Visual Studio, cài thêm **SAP Crystal Reports, developer version for Microsoft Visual Studio**.
3. Đóng Visual Studio trước khi chạy bộ cài bằng quyền Administrator.
4. Xác nhận các assembly `CrystalDecisions.*` đã được đăng ký trong `C:\Windows\Microsoft.NET\assembly`.
5. Giữ cấu hình project ở `x64`; không chuyển về `AnyCPU`.

Ba nguồn dữ liệu dành cho báo cáo đã được tách thành stored procedure:

- `sp_BaoCao_BangDiemMonHoc`: bảng điểm một môn của lớp.
- `sp_BaoCao_TongKetLop`: tổng kết học kỳ của lớp.
- `sp_BaoCao_PhieuKetQuaHocSinh`: phiếu kết quả cá nhân.

Lược đồ dữ liệu nằm tại `QL_DiemHocTap/Reports/BaoCaoDataSet.xsd`. Ba mẫu `rptBangDiemMonHoc.rpt`, `rptTongKetLop.rpt` và `rptPhieuKetQuaHocSinh.rpt` đã có trong dự án; MSBuild tự sao chép chúng vào thư mục `Reports` của bản chạy. Có thể tạo lại mẫu bằng `tools/GenerateCrystalReports.ps1` và kiểm tra xuất PDF bằng `tools/SmokeTestCrystalReports.ps1`.

## Quy tắc tính điểm và xếp loại

Điểm trung bình môn được tính theo hệ số:

```text
Điểm TB môn = Tổng(Điểm số × Hệ số) / Tổng hệ số
```

Kết quả được làm tròn đến một chữ số thập phân. Điểm trung bình chung là trung bình cộng của các môn đã có điểm.

| Học lực | Điều kiện |
| --- | --- |
| Giỏi | Điểm TB ≥ 8,0 và điểm môn thấp nhất ≥ 6,5 |
| Khá | Điểm TB ≥ 6,5 và điểm môn thấp nhất ≥ 5,0 |
| Trung bình | Điểm TB ≥ 5,0 và điểm môn thấp nhất ≥ 3,5 |
| Yếu | Điểm TB ≥ 3,5 và điểm môn thấp nhất ≥ 2,0 |
| Kém | Các trường hợp còn lại |

Danh hiệu được xác định từ học lực và hạnh kiểm:

- **Học sinh Giỏi**: học lực Giỏi và hạnh kiểm Tốt.
- **Học sinh Tiên tiến**: học lực Giỏi/Khá và hạnh kiểm Tốt/Khá.
- **Hoàn thành**: học lực Trung bình và hạnh kiểm từ Trung bình trở lên.
- **Chưa hoàn thành**: các trường hợp còn lại hoặc chưa đủ điểm.

## Phím tắt

### Cửa sổ chính

| Phím | Chức năng |
| --- | --- |
| `Ctrl+L` | Quản lý lớp học |
| `Ctrl+H` | Quản lý học sinh |
| `Ctrl+O` | Quản lý môn học |
| `Ctrl+G` | Cấu hình chương trình học theo năm |
| `Ctrl+P` | Nhập điểm |
| `Ctrl+T` | Tra cứu điểm |
| `Ctrl+X` | Tổng kết và xếp loại |
| `Ctrl+B` | Báo cáo kết quả học tập |

### Biểu mẫu dữ liệu

| Phím | Chức năng |
| --- | --- |
| `Ctrl+N` | Thêm mới |
| `Ctrl+S` | Lưu dữ liệu |
| `Ctrl+E` | Sửa dữ liệu |
| `Delete` | Xóa bản ghi được chọn |
| `F5` | Nạp lại hoặc tra cứu dữ liệu |
| `Esc` | Hủy thao tác hoặc đóng biểu mẫu |

## Kiểm tra dữ liệu

Tầng nghiệp vụ thực hiện các kiểm tra chính:

- Mã và tên của các danh mục không được để trống.
- Khối lớp phải nằm trong khoảng từ 6 đến 9.
- Tuổi học sinh phải nằm trong khoảng hợp lý từ 10 đến 20 tuổi.
- Điểm số phải từ 0 đến 10.
- Chỉ được nhập điểm cho môn thuộc chương trình của khối và năm học tương ứng.
- Học kỳ chỉ nhận giá trị 1 hoặc 2.
- Hạnh kiểm nhận một trong các giá trị: Tốt, Khá, Trung bình, Yếu.
- Không được xóa lớp vẫn còn học sinh.
- Học sinh khối 9 không được thực hiện nghiệp vụ lên lớp tiếp theo.

## Phạm vi hiện tại

Phiên bản hiện tại tập trung vào các nghiệp vụ quản lý điểm và tổng kết học kỳ. Chương trình chưa bao gồm:

- Đăng nhập và phân quyền người dùng.
- Xuất Excel bằng một màn hình riêng (Crystal Report Viewer vẫn hỗ trợ các định dạng xuất có sẵn của runtime).
- Sao lưu và phục hồi CSDL từ giao diện.
- Lưu lâu dài cấu hình được nhập tại hộp thoại kết nối; cấu hình này chỉ áp dụng trong phiên chạy hiện tại.

## Ghi chú bảo mật

- Nên sử dụng tài khoản SQL Server có quyền tối thiểu cần thiết thay vì tài khoản quản trị hệ thống.
- Không lưu mật khẩu thật trực tiếp trong mã nguồn khi triển khai thực tế.
- Nên ưu tiên Windows Authentication trong môi trường hỗ trợ.
- Đây là ứng dụng phục vụ học tập, chưa được thiết kế để triển khai trực tiếp trong môi trường sản xuất.

