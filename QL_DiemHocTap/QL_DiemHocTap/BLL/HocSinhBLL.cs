using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class HocSinhBLL
    {
        private readonly HocSinhDAL _dal = new HocSinhDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public DataTable GetByLop(string maLop)
        {
            return _dal.GetByLop(maLop);
        }

        public void Insert(HocSinhDTO dto)
        {
            Validate(dto);
            _dal.Insert(dto);
        }

        public void Update(HocSinhDTO dto)
        {
            Validate(dto);
            _dal.Update(dto);
        }

        public void Delete(string maHocSinh)
        {
            if (string.IsNullOrWhiteSpace(maHocSinh))
                throw new ArgumentException("Mã học sinh không hợp lệ!");

            _dal.Delete(maHocSinh);
        }

        public void ChuyenLop(string maHocSinh, string maLopMoi)
        {
            if (string.IsNullOrWhiteSpace(maHocSinh) || string.IsNullOrWhiteSpace(maLopMoi))
                throw new ArgumentException("Mã học sinh và mã lớp mới không được để trống!");

            _dal.ChuyenLop(maHocSinh, maLopMoi);
        }

        private void Validate(HocSinhDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaHocSinh))
                throw new ArgumentException("Mã học sinh không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.HoTen))
                throw new ArgumentException("Họ và tên học sinh không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.MaLop))
                throw new ArgumentException("Vui lòng chọn lớp học cho học sinh!");

            int age = DateTime.Today.Year - dto.NgaySinh.Year;
            if (dto.NgaySinh > DateTime.Today || age < 10 || age > 20)
                throw new ArgumentException("Năm sinh học sinh THCS không hợp lệ (độ tuổi hợp lý: 10 - 20 tuổi)!");
        }
    }
}
