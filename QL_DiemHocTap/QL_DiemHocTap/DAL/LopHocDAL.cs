using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class LopHocDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteDataTable("sp_LopHoc_GetAll");
        }

        public DataTable GetByKhoiVaNamHoc(int? khoiLop, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@KhoiLop", SqlDbType.Int) { Value = (object)khoiLop ?? DBNull.Value },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = (object)namHoc ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteDataTable("sp_LopHoc_GetByKhoiVaNamHoc", p);
        }

        public bool Insert(LopHocDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = dto.MaLop },
                new SqlParameter("@TenLop", SqlDbType.NVarChar, 50) { Value = dto.TenLop },
                new SqlParameter("@KhoiLop", SqlDbType.Int) { Value = dto.KhoiLop },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = dto.NamHoc },
                new SqlParameter("@GVCN", SqlDbType.NVarChar, 100) { Value = (object)dto.GVCN ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LopHoc_Insert", p) > 0;
        }

        public bool Update(LopHocDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = dto.MaLop },
                new SqlParameter("@TenLop", SqlDbType.NVarChar, 50) { Value = dto.TenLop },
                new SqlParameter("@KhoiLop", SqlDbType.Int) { Value = dto.KhoiLop },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = dto.NamHoc },
                new SqlParameter("@GVCN", SqlDbType.NVarChar, 100) { Value = (object)dto.GVCN ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LopHoc_Update", p) > 0;
        }

        public bool Delete(string maLop)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LopHoc_Delete", p) > 0;
        }

        public bool LenLop(string maLopCu, string maLopMoi, string tenLopMoi, string namHocMoi, string gvcnMoi)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLopCu", SqlDbType.VarChar, 10) { Value = maLopCu },
                new SqlParameter("@MaLopMoi", SqlDbType.VarChar, 10) { Value = maLopMoi },
                new SqlParameter("@TenLopMoi", SqlDbType.NVarChar, 50) { Value = tenLopMoi },
                new SqlParameter("@NamHocMoi", SqlDbType.VarChar, 20) { Value = namHocMoi },
                new SqlParameter("@GVCNMoi", SqlDbType.NVarChar, 100) { Value = (object)gvcnMoi ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LopHoc_LenLop", p) >= 0;
        }
    }
}
