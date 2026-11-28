using System;

namespace QL_DiemHocTap.DTO
{
    public class TongKetDTO
    {
        public int MaTongKet { get; set; }
        public string MaHocSinh { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinhText { get; set; }
        public string MaLop { get; set; }
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public string HanhKiem { get; set; }
        public double? DiemTB { get; set; }
        public string HocLuc { get; set; }
        public string XepLoai { get; set; }

        public TongKetDTO()
        {
            HanhKiem = "Tốt";
        }
    }
}
