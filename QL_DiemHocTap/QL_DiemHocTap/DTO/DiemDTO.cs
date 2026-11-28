using System;

namespace QL_DiemHocTap.DTO
{
    public class DiemDTO
    {
        public int MaDiem { get; set; }
        public string MaHocSinh { get; set; }
        public string HoTen { get; set; }
        public string MaMonHoc { get; set; }
        public string TenMonHoc { get; set; }
        public string MaLoaiDiem { get; set; }
        public string TenLoaiDiem { get; set; }
        public double HeSo { get; set; }
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public double DiemSo { get; set; }
        public DateTime NgayKiemTra { get; set; }

        public DiemDTO()
        {
            HocKy = 1;
            NgayKiemTra = DateTime.Now;
        }
    }
}
