using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class DiemBLL
    {
        private readonly DiemDAL _dal = new DiemDAL();

        public DataTable GetByHocSinhMonHocKy(string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            return _dal.GetByHocSinhMonHocKy(maHocSinh, maMonHoc, hocKy, namHoc);
        }

        public DataTable GetBangDiemMonHocLop(string maLop, string maMonHoc, int hocKy, string namHoc)
        {
            return _dal.GetBangDiemMonHocLop(maLop, maMonHoc, hocKy, namHoc);
        }

        public int Insert(DiemDTO dto)
        {
            Validate(dto);
            return _dal.Insert(dto);
        }

        public DataTable TraCuu(string maLop, string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                throw new ArgumentException("Chưa chọn lớp học!");
            if (hocKy != 1 && hocKy != 2)
                throw new ArgumentException("Học kỳ phải là 1 hoặc 2!");
            if (string.IsNullOrWhiteSpace(namHoc))
                throw new ArgumentException("Năm học không được để trống!");
            return _dal.TraCuu(maLop, maHocSinh, maMonHoc, hocKy, namHoc);
        }

        public void Update(int maDiem, string maLoaiDiem, double diemSo, DateTime? ngayKiemTra = null)
        {
            if (maDiem <= 0)
                throw new ArgumentException("Mã điểm không hợp lệ!");
            if (string.IsNullOrWhiteSpace(maLoaiDiem))
                throw new ArgumentException("Chưa chọn loại điểm!");
            if (diemSo < 0.0 || diemSo > 10.0)
                throw new ArgumentException("Điểm số phải từ 0 đến 10!");

            _dal.Update(maDiem, maLoaiDiem, diemSo, ngayKiemTra);
        }

        public void Delete(int maDiem)
        {
            if (maDiem <= 0)
                throw new ArgumentException("Mã điểm không hợp lệ!");

            _dal.Delete(maDiem);
        }

        private void Validate(DiemDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaHocSinh))
                throw new ArgumentException("Chưa chọn học sinh!");
            if (string.IsNullOrWhiteSpace(dto.MaMonHoc))
                throw new ArgumentException("Chưa chọn môn học!");
            if (string.IsNullOrWhiteSpace(dto.MaLoaiDiem))
                throw new ArgumentException("Chưa chọn loại điểm!");
            if (dto.DiemSo < 0.0 || dto.DiemSo > 10.0)
                throw new ArgumentException("Điểm số phải từ 0 đến 10!");
            if (dto.HocKy != 1 && dto.HocKy != 2)
                throw new ArgumentException("Học kỳ phải là 1 hoặc 2!");
            if (string.IsNullOrWhiteSpace(dto.NamHoc))
                throw new ArgumentException("Chưa chọn năm học!");
        }
    }
}
