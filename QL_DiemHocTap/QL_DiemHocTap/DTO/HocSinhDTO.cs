using System;

namespace QL_DiemHocTap.DTO
{
    public class HocSinhDTO
    {
        public string MaHocSinh { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string GioiTinhText => GioiTinh ? "Nam" : "Nữ";
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public int KhoiLop { get; set; }
        public string NamHoc { get; set; }

        public HocSinhDTO()
        {
            NgaySinh = DateTime.Now.AddYears(-12);
            GioiTinh = true;
        }
    }
}
