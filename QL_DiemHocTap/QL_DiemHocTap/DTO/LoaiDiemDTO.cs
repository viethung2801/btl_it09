using System;

namespace QL_DiemHocTap.DTO
{
    public class LoaiDiemDTO
    {
        public string MaLoaiDiem { get; set; }
        public string TenLoaiDiem { get; set; }
        public double HeSo { get; set; }

        public LoaiDiemDTO()
        {
            HeSo = 1.0;
        }

        public LoaiDiemDTO(string ma, string ten, double heSo)
        {
            MaLoaiDiem = ma;
            TenLoaiDiem = ten;
            HeSo = heSo;
        }
    }
}
