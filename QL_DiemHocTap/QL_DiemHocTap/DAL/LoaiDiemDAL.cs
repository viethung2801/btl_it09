using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class LoaiDiemDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteDataTable("sp_LoaiDiem_GetAll");
        }

        public bool Insert(LoaiDiemDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLoaiDiem", SqlDbType.VarChar, 10) { Value = dto.MaLoaiDiem },
                new SqlParameter("@TenLoaiDiem", SqlDbType.NVarChar, 50) { Value = dto.TenLoaiDiem },
                new SqlParameter("@HeSo", SqlDbType.Float) { Value = dto.HeSo }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LoaiDiem_Insert", p) > 0;
        }

        public bool Update(LoaiDiemDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLoaiDiem", SqlDbType.VarChar, 10) { Value = dto.MaLoaiDiem },
                new SqlParameter("@TenLoaiDiem", SqlDbType.NVarChar, 50) { Value = dto.TenLoaiDiem },
                new SqlParameter("@HeSo", SqlDbType.Float) { Value = dto.HeSo }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LoaiDiem_Update", p) > 0;
        }

        public bool Delete(string maLoaiDiem)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLoaiDiem", SqlDbType.VarChar, 10) { Value = maLoaiDiem }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_LoaiDiem_Delete", p) > 0;
        }
    }
}
