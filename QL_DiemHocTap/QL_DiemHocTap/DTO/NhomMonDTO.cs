using System;

namespace QL_DiemHocTap.DTO
{
    public class NhomMonDTO
    {
        public string MaNhomMon { get; set; }
        public string TenNhomMon { get; set; }
        public string GhiChu { get; set; }

        public NhomMonDTO() { }

        public NhomMonDTO(string ma, string ten, string ghiChu)
        {
            MaNhomMon = ma;
            TenNhomMon = ten;
            GhiChu = ghiChu;
        }
    }
}
