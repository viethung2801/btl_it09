# Đặc tả mẫu Crystal Reports

Các mẫu dùng khổ A4, phông chữ Unicode và ba vùng văn bản có tên `ReportContextObject`, `ReportBodyObject`, `GeneratedAtObject`. Dữ liệu được lấy từ các stored procedure, định dạng tại `BaoCaoTextFormatter` rồi gán vào mẫu; mẫu không lưu tài khoản SQL. Tên file và tên vùng văn bản phải giữ nguyên để màn hình báo cáo nạp đúng mẫu.

## `rptBangDiemMonHoc.rpt`

- Nguồn dữ liệu: bảng `BangDiemMonHoc` trả về từ `sp_BaoCao_BangDiemMonHoc`.
- Tiêu đề: **BẢNG ĐIỂM MÔN HỌC**.
- Phần đầu: `TenLop`, `TenMonHoc`, `HocKy`, `NamHoc`.
- Nhóm theo `MaHocSinh`; hiển thị `HoTen` một lần cho mỗi học sinh.
- Chi tiết: `TenLoaiDiem`, `HeSo`, `DiemSo`, `NgayKiemTra`.
- Cuối nhóm: `DiemTBMon`.

## `rptTongKetLop.rpt`

- Nguồn dữ liệu: bảng `TongKetLop` trả về từ `sp_BaoCao_TongKetLop`.
- Tiêu đề: **BẢNG TỔNG KẾT HỌC KỲ**.
- Phần đầu: `TenLop`, `KhoiLop`, `HocKy`, `NamHoc`.
- Chi tiết dạng bảng: số thứ tự, `MaHocSinh`, `HoTen`, `GioiTinhText`, `HanhKiem`, `DiemTB`, `HocLuc`, `XepLoai`.
- Cuối báo cáo: tổng số học sinh.

## `rptPhieuKetQuaHocSinh.rpt`

- Nguồn dữ liệu: bảng `PhieuKetQuaHocSinh` trả về từ `sp_BaoCao_PhieuKetQuaHocSinh`.
- Tiêu đề: **PHIẾU KẾT QUẢ HỌC TẬP**.
- Phần đầu: `MaHocSinh`, `HoTen`, `NgaySinh`, `GioiTinhText`, `TenLop`, `HocKy`, `NamHoc`.
- Chi tiết: `TenMonHoc`, `SoDauDiem`, `DiemTBMon`.
- Cuối báo cáo: `HanhKiem`, `DiemTB`, `HocLuc`, `XepLoai`.

Ba file `.rpt` được đặt cùng thư mục này. MSBuild sao chép chúng vào `bin/<Configuration>/Reports` khi biên dịch.

Để tạo lại các mẫu bằng Crystal Reports runtime SP40 x64, chạy Windows PowerShell 5.1 ở chế độ 64-bit:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -STA -File .\tools\GenerateCrystalReports.ps1
```
