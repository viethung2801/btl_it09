using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class LoaiDiemBLL
    {
        private readonly LoaiDiemDAL _dal = new LoaiDiemDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public void Insert(LoaiDiemDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaLoaiDiem))
                throw new ArgumentException("Mã loại điểm không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenLoaiDiem))
                throw new ArgumentException("Tên loại điểm không được để trống!");
            if (dto.HeSo <= 0)
                throw new ArgumentException("Hệ số điểm phải lớn hơn 0!");

            _dal.Insert(dto);
        }

        public void Update(LoaiDiemDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaLoaiDiem))
                throw new ArgumentException("Mã loại điểm không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.TenLoaiDiem))
                throw new ArgumentException("Tên loại điểm không được để trống!");
            if (dto.HeSo <= 0)
                throw new ArgumentException("Hệ số điểm phải lớn hơn 0!");

            _dal.Update(dto);
        }

        public void Delete(string maLoaiDiem)
        {
            if (string.IsNullOrWhiteSpace(maLoaiDiem))
                throw new ArgumentException("Mã loại điểm không hợp lệ!");

            _dal.Delete(maLoaiDiem);
        }
    }
}
