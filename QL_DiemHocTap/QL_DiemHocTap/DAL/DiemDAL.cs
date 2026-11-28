using System;
using System.Data;
using System.Data.SqlClient;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.DAL
{
    public class DiemDAL
    {
        public DataTable GetByHocSinhMonHocKy(string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = maHocSinh },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_Diem_GetByHocSinhMonHocKy", p);
        }

        public DataTable GetBangDiemMonHocLop(string maLop, string maMonHoc, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_Diem_GetBangDiemMonHocLop", p);
        }

        public int Insert(DiemDTO dto)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = dto.MaHocSinh },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = dto.MaMonHoc },
                new SqlParameter("@MaLoaiDiem", SqlDbType.VarChar, 10) { Value = dto.MaLoaiDiem },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = dto.HocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = dto.NamHoc },
                new SqlParameter("@DiemSo", SqlDbType.Float) { Value = dto.DiemSo },
                new SqlParameter("@NgayKiemTra", SqlDbType.DateTime) { Value = dto.NgayKiemTra }
            };
            object res = DatabaseHelper.ExecuteScalar("sp_Diem_Insert", p);
            return res != null ? Convert.ToInt32(res) : 0;
        }

        public DataTable TraCuu(string maLop, string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaLop", SqlDbType.VarChar, 10) { Value = maLop },
                new SqlParameter("@MaHocSinh", SqlDbType.VarChar, 15) { Value = (object)maHocSinh ?? DBNull.Value },
                new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = (object)maMonHoc ?? DBNull.Value },
                new SqlParameter("@HocKy", SqlDbType.Int) { Value = hocKy },
                new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc }
            };
            return DatabaseHelper.ExecuteDataTable("sp_Diem_TraCuu", p);
        }

        public bool Update(int maDiem, string maLoaiDiem, double diemSo, DateTime? ngayKiemTra = null)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaDiem", SqlDbType.Int) { Value = maDiem },
                new SqlParameter("@MaLoaiDiem", SqlDbType.VarChar, 10) { Value = maLoaiDiem },
                new SqlParameter("@DiemSo", SqlDbType.Float) { Value = diemSo },
                new SqlParameter("@NgayKiemTra", SqlDbType.DateTime) { Value = (object)ngayKiemTra ?? DBNull.Value }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_Diem_Update", p) > 0;
        }

        public bool Delete(int maDiem)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@MaDiem", SqlDbType.Int) { Value = maDiem }
            };
            return DatabaseHelper.ExecuteNonQuery("sp_Diem_Delete", p) > 0;
        }
    }
}
