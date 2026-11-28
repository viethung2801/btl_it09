using System;
using System.Data;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class TongKetBLL
    {
        private readonly TongKetDAL _dal = new TongKetDAL();

        public DataTable GetDanhSachTongKetLop(string maLop, int hocKy, string namHoc)
        {
            return _dal.GetDanhSachTongKetLop(maLop, hocKy, namHoc);
        }

        public DataTable TinhDiemTBMonHocSinh(string maHocSinh, string maMonHoc, int hocKy, string namHoc)
        {
            return _dal.TinhDiemTBMonHocSinh(maHocSinh, maMonHoc, hocKy, namHoc);
        }

        public DataTable TinhTongKetLop(string maLop, int hocKy, string namHoc)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                throw new ArgumentException("Chưa chọn lớp học!");
            if (hocKy != 1 && hocKy != 2)
                throw new ArgumentException("Học kỳ phải là 1 hoặc 2!");
            if (string.IsNullOrWhiteSpace(namHoc))
                throw new ArgumentException("Năm học không được để trống!");

            DataTable table = _dal.TinhTongKetLop(maLop, hocKy, namHoc);
            foreach (DataRow row in table.Rows)
            {
                string hanhKiem = row["HanhKiem"] == DBNull.Value ? "Tốt" : row["HanhKiem"].ToString();
                if (string.IsNullOrWhiteSpace(hanhKiem)) hanhKiem = "Tốt";

                int soMonCoDiem = Convert.ToInt32(row["SoMonCoDiem"]);
                if (soMonCoDiem > 0 && row["DiemTB"] != DBNull.Value && row["DiemThapNhat"] != DBNull.Value)
                {
                    double diemTB = Convert.ToDouble(row["DiemTB"]);
                    double diemThapNhat = Convert.ToDouble(row["DiemThapNhat"]);
                    string hocLuc = XepLoaiHocLuc(diemTB, diemThapNhat);
                    row["HanhKiem"] = hanhKiem;
                    row["HocLuc"] = hocLuc;
                    row["XepLoai"] = XepLoaiDanhHieu(hocLuc, hanhKiem);
                }
                else
                {
                    row["HanhKiem"] = hanhKiem;
                    row["DiemTB"] = DBNull.Value;
                    row["HocLuc"] = "Chưa đủ điểm";
                    row["XepLoai"] = "Chưa hoàn thành";
                }
            }
            return table;
        }

        /// <summary>
        /// Xếp loại học lực dựa trên Điểm TB và Điểm thấp nhất các môn
        /// </summary>
        public string XepLoaiHocLuc(double dtb, double minDiem)
        {
            if (dtb >= 8.0 && minDiem >= 6.5)
                return "Giỏi";
            if (dtb >= 6.5 && minDiem >= 5.0)
                return "Khá";
            if (dtb >= 5.0 && minDiem >= 3.5)
                return "Trung bình";
            if (dtb >= 3.5 && minDiem >= 2.0)
                return "Yếu";
            return "Kém";
        }

        /// <summary>
        /// Xếp loại danh hiệu thi đua kết hợp Học lực và Hạnh kiểm
        /// </summary>
        public string XepLoaiDanhHieu(string hocLuc, string hanhKiem)
        {
            if (hocLuc == "Giỏi" && hanhKiem == "Tốt")
                return "Học sinh Giỏi";
            if ((hocLuc == "Giỏi" || hocLuc == "Khá") && (hanhKiem == "Tốt" || hanhKiem == "Khá"))
                return "Học sinh Tiên tiến";
            if (hocLuc == "Trung bình" && (hanhKiem == "Tốt" || hanhKiem == "Khá" || hanhKiem == "Trung bình"))
                return "Hoàn thành";
            return "Chưa hoàn thành";
        }

        public void LuuXepLoai(TongKetDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MaHocSinh))
                throw new ArgumentException("Mã học sinh không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.MaLop))
                throw new ArgumentException("Mã lớp không được để trống!");
            if (string.IsNullOrWhiteSpace(dto.NamHoc))
                throw new ArgumentException("Năm học không được để trống!");

            // Kiểm tra ràng buộc hợp lệ tại tầng Application
            if (dto.HocKy != 1 && dto.HocKy != 2)
                throw new ArgumentException("Học kỳ phải là 1 hoặc 2!");
            if (dto.HanhKiem != "Tốt" && dto.HanhKiem != "Khá" && dto.HanhKiem != "Trung bình" && dto.HanhKiem != "Yếu")
                throw new ArgumentException("Hạnh kiểm phải là một trong các giá trị: Tốt, Khá, Trung bình, Yếu!");

            _dal.LuuXepLoai(dto);
        }
    }
}
