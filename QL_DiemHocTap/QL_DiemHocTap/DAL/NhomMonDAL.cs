using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class NhomMonDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteDataTable("sp_NhomMon_GetAll");
        }

        public bool Insert(NhomMonDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaNhomMon", SqlDbType.VarChar, 10) { Value = dto.MaNhomMon },
                new SqlParameter("@TenNhomMon", SqlDbType.NVarChar, 100) { Value = dto.TenNhomMon },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object)dto.GhiChu ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_NhomMon_Insert", p) > 0;
        }

        public bool Update(NhomMonDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaNhomMon", SqlDbType.VarChar, 10) { Value = dto.MaNhomMon },
                new SqlParameter("@TenNhomMon", SqlDbType.NVarChar, 100) { Value = dto.TenNhomMon },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object)dto.GhiChu ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_NhomMon_Update", p) > 0;
        }

        public bool Delete(string maNhomMon)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaNhomMon", SqlDbType.VarChar, 10) { Value = maNhomMon }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_NhomMon_Delete", p) > 0;
        }
    }
}
