using System;
using System.Data;
using QL_DiemHocTap.DAL;

namespace QL_DiemHocTap.BLL
{
    public class BaoCaoBLL
    {
        private readonly BaoCaoDAL _dal = new BaoCaoDAL();

        public DataTable GetBangDiemMonHoc(string maLop, string maMonHoc, int hocKy, string namHoc)
        {
            ValidateHocKyNamHoc(hocKy, namHoc);
            if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Chưa chọn lớp học!");
            if (string.IsNullOrWhiteSpace(maMonHoc)) throw new ArgumentException("Chưa chọn môn học!");
            return _dal.GetBangDiemMonHoc(maLop, maMonHoc, hocKy, namHoc);
        }

        public DataTable GetTongKetLop(string maLop, int hocKy, string namHoc)
        {
            ValidateHocKyNamHoc(hocKy, namHoc);
            if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Chưa chọn lớp học!");
            return _dal.GetTongKetLop(maLop, hocKy, namHoc);
        }

        public DataTable GetPhieuKetQuaHocSinh(string maHocSinh, int hocKy, string namHoc)
        {
            ValidateHocKyNamHoc(hocKy, namHoc);
            if (string.IsNullOrWhiteSpace(maHocSinh)) throw new ArgumentException("Chưa chọn học sinh!");
            return _dal.GetPhieuKetQuaHocSinh(maHocSinh, hocKy, namHoc);
        }

        private static void ValidateHocKyNamHoc(int hocKy, string namHoc)
        {
            if (hocKy != 1 && hocKy != 2) throw new ArgumentException("Học kỳ phải là 1 hoặc 2!");
            if (string.IsNullOrWhiteSpace(namHoc)) throw new ArgumentException("Năm học không được để trống!");
        }
    }
}
