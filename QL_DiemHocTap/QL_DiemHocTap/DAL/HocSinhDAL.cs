using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class HocSinhDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteDataTable("sp_HocSinh_GetAll");
        }

        public DataTable GetByLop(string maLop)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop }
            };
            return DatabaseHelper.ExecuteDataTable("sp_HocSinh_GetByLop", p);
        }

        public bool Insert(HocSinhDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = dto.MaHocSinh },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = dto.HoTen },
                new SqlParameter("@NgaySinh", SqlDbType.DateTime) { Value = dto.NgaySinh },
                new SqlParameter("@GioiTinh", SqlDbType.Bit) { Value = dto.GioiTinh },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 255) { Value = (object)dto.DiaChi ?? DBNull.Value },
                new SqlParameter("@DienThoai", SqlDbType.VarChar, 15) { Value = (object)dto.DienThoai ?? DBNull.Value },
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = dto.MaLop }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_HocSinh_Insert", p) > 0;
        }

        public bool Update(HocSinhDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = dto.MaHocSinh },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = dto.HoTen },
                new SqlParameter("@NgaySinh", SqlDbType.DateTime) { Value = dto.NgaySinh },
                new SqlParameter("@GioiTinh", SqlDbType.Bit) { Value = dto.GioiTinh },
                new SqlParameter("@DiaChi", SqlDbType.NVarChar, 255) { Value = (object)dto.DiaChi ?? DBNull.Value },
                new SqlParameter("@DienThoai", SqlDbType.VarChar, 15) { Value = (object)dto.DienThoai ?? DBNull.Value },
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = dto.MaLop }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_HocSinh_Update", p) > 0;
        }

        public bool Delete(string maHocSinh)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = maHocSinh }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_HocSinh_Delete", p) > 0;
        }

        public bool ChuyenLop(string maHocSinh, string maLopMoi)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = maHocSinh },
                new SqlParameter("@MaLopMoi", SqlDbType.VarChar, 10) { Value = maLopMoi }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_HocSinh_ChuyenLop", p) > 0;
        }
    }
}
