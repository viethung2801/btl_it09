using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class TongKetDAL
    {
        public DataTable TinhDiemTBMonHocSinh(string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = maHocSinh },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_TongKet_TinhDiemTBMonHocSinh", p);
        }

        public DataTable GetDanhSachTongKetLop(string maLop, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_TongKet_GetDanhSachTongKetLop", p);
        }

        public DataTable TinhTongKetLop(string maLop, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_TongKet_TinhTongKetLop", p);
        }

        public bool LuuXepLoai(TongKetDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = dto.MaHocSinh },
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = dto.MaLop },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = dto.HocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = dto.NamHoc },
                new SqlParameter("@HanhKiem", SqlDbType.NVarChar, 20) { Value = dto.HanhKiem },
                new SqlParameter("@DiemTB", SqlDbType.Float) { Value = (object)dto.DiemTB ?? DBNull.Value },
                new SqlParameter("@HocLuc", SqlDbType.NVarChar, 20) { Value = (object)dto.HocLuc ?? DBNull.Value },
                new SqlParameter("@XepLoai", SqlDbType.NVarChar, 50) { Value = (object)dto.XepLoai ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_TongKet_LuuXepLoai", p) >= 0;
        }
    }
}
