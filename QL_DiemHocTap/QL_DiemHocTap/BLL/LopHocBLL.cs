using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class LopHocBLL
    {
        private readonly LopHocDAL _dal = new LopHocDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public DataTable GetByKhoiVaNamHoc(int? khoiLop, string namHoc)
        {
            return _dal.GetByKhoiVaNamHoc(khoiLop, namHoc);
        }

        public void Insert(LopHocDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaLop))
                throw new ArgumentException("Mã lớp không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenLop))
                throw new ArgumentException("Tên lớp không được để trống!");
            if (dto.KhoiLop < 6 || dto.KhoiLop > 9)
                throw new ArgumentException("Khối lớp phải từ 6 đến 9!");
            if (string.IsNullOrWhiteSpace(dto.NamHoc))
                throw new ArgumentException("Năm học không được để trống!");

            _dal.Insert(dto);
        }

        public void Update(LopHocDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaLop))
                throw new ArgumentException("Mã lớp không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenLop))
                throw new ArgumentException("Tên lớp không được để trống!");
            if (dto.KhoiLop < 6 || dto.KhoiLop > 9)
                throw new ArgumentException("Khối lớp phải từ 6 đến 9!");
            if (string.IsNullOrWhiteSpace(dto.NamHoc))
                throw new ArgumentException("Năm học không được để trống!");

            _dal.Update(dto);
        }

        public void Delete(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                throw new ArgumentException("Mã lớp không hợp lệ!");

            _dal.Delete(maLop);
        }

        public void LenLop(string maLopCu, string maLopMoi, string tenLopMoi, string namHocMoi, string gvcnMoi)
        {
            if (string.IsNullOrWhiteSpace(maLopCu) || string.IsNullOrWhiteSpace(maLopMoi) || string.IsNullOrWhiteSpace(tenLopMoi))
                throw new ArgumentException("Thông tin chuyển lớp/lên lớp không được để trống!");

            _dal.LenLop(maLopCu, maLopMoi, tenLopMoi, namHocMoi, gvcnMoi);
        }
    }
}
