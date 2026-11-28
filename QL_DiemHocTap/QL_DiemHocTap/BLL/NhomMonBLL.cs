using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class NhomMonBLL
    {
        private readonly NhomMonDAL _dal = new NhomMonDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public void Insert(NhomMonDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaNhomMon))
                throw new ArgumentException("Mã nhóm môn không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenNhomMon))
                throw new ArgumentException("Tên nhóm môn không được để trống!");

            _dal.Insert(dto);
        }

        public void Update(NhomMonDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaNhomMon))
                throw new ArgumentException("Mã nhóm môn không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenNhomMon))
                throw new ArgumentException("Tên nhóm môn không được để trống!");

            _dal.Update(dto);
        }

        public void Delete(string maNhomMon)
        {
            if (string.IsNullOrWhiteSpace(maNhomMon))
                throw new ArgumentException("Mã nhóm môn không hợp lệ!");

            _dal.Delete(maNhomMon);
        }
    }
}
