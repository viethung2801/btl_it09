using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class MonHocBLL
    {
        private readonly MonHocDAL _dal = new MonHocDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public DataTable GetByKhoiVaNamHoc(int khoiLop, string namHoc)
        {
            if (khoiLop < 6 || khoiLop > 9)
                throw new ArgumentException("Khối lớp phải từ 6 đến 9!");
            if (string.IsNullOrWhiteSpace(namHoc))
                throw new ArgumentException("Năm học không được để trống!");

            return _dal.GetByKhoiVaNamHoc(khoiLop, namHoc);
        }

        public void Insert(MonHocDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaMonHoc))
                throw new ArgumentException("Mã môn học không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenMonHoc))
                throw new ArgumentException("Tên môn học không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.MaNhomMon))
                throw new ArgumentException("Vui lòng chọn nhóm môn học!");
            _dal.Insert(dto);
        }

        public void Update(MonHocDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaMonHoc))
                throw new ArgumentException("Mã môn học không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenMonHoc))
                throw new ArgumentException("Tên môn học không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.MaNhomMon))
                throw new ArgumentException("Vui lòng chọn nhóm môn học!");
            _dal.Update(dto);
        }

        public void Delete(string maMonHoc)
        {
            if (string.IsNullOrWhiteSpace(maMonHoc))
                throw new ArgumentException("Mã môn học không hợp lệ!");

            _dal.Delete(maMonHoc);
        }
    }
}
