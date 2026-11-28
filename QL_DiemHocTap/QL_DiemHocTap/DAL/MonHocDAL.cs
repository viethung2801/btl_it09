using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class MonHocDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteDataTable("sp_MonHoc_GetAll");
        }

        public DataTable GetByKhoiVaNamHoc(int khoiLop, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@KhoiLop", SqlDbType.Int) { Value = khoiLop },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_MonHoc_GetByKhoiVaNamHoc", p);
        }

        public bool Insert(MonHocDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = dto.MaMonHoc },
                new SqlParameter("@TenMonHoc", SqlDbType.NVarChar, 100) { Value = dto.TenMonHoc },
                new SqlParameter("@MaNhomMon", SqlDbType.VarChar, 10) { Value = dto.MaNhomMon }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_MonHoc_Insert", p) > 0;
        }

        public bool Update(MonHocDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = dto.MaMonHoc },
                new SqlParameter("@TenMonHoc", SqlDbType.NVarChar, 100) { Value = dto.TenMonHoc },
                new SqlParameter("@MaNhomMon", SqlDbType.VarChar, 10) { Value = dto.MaNhomMon }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_MonHoc_Update", p) > 0;
        }

        public bool Delete(string maMonHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_MonHoc_Delete", p) > 0;
        }
    }
}
