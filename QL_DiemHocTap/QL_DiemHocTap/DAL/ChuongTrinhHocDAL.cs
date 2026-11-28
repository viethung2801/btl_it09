using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class ChuongTrinhHocDAL
    {
        public DataTable GetDanhSach(int khoiLop, string namHoc)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@KhoiLop", SqlDbType.Int) { Value = khoiLop },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_ChuongTrinhHoc_GetDanhSach", p);
        }

        public void SaveDanhSach(IEnumerable<ChuongTrinhHocDTO> danhSach)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (ChuongTrinhHocDTO dto in danhSach)
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_ChuongTrinhHoc_Set", conn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@MaMonHoc", SqlDbType.VarChar, 10).Value = dto.MaMonHoc;
                                cmd.Parameters.Add("@KhoiLop", SqlDbType.Int).Value = dto.KhoiLop;
                                cmd.Parameters.Add("@NamHoc", SqlDbType.VarChar, 20).Value = dto.NamHoc;
                                cmd.Parameters.Add("@ApDung", SqlDbType.Bit).Value = dto.ApDung;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
