using System.Data;
using System.Data.SqlClient;

namespace QL_DiemHocTap.DAL
{
    public class BaoCaoDAL
    {
        public DataTable GetBangDiemMonHoc(string maLop, string maMonHoc, int hocKy, string namHoc)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            DataTable table = DatabaseHelper.ExecuteDataTable("sp_BaoCao_BangDiemMonHoc", p);
            table.TableName = "BangDiemMonHoc";
            return table;
        }

        public DataTable GetTongKetLop(string maLop, int hocKy, string namHoc)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            DataTable table = DatabaseHelper.ExecuteDataTable("sp_BaoCao_TongKetLop", p);
            table.TableName = "TongKetLop";
            return table;
        }

        public DataTable GetPhieuKetQuaHocSinh(string maHocSinh, int hocKy, string namHoc)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = maHocSinh },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            DataTable table = DatabaseHelper.ExecuteDataTable("sp_BaoCao_PhieuKetQuaHocSinh", p);
            table.TableName = "PhieuKetQuaHocSinh";
            return table;
        }
    }
}
