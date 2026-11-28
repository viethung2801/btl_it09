using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using QL_DiemHocTap.DAL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.BLL
{
    public class ChuongTrinhHocBLL
    {
        private readonly ChuongTrinhHocDAL _dal = new ChuongTrinhHocDAL();

        public DataTable GetDanhSach(int khoiLop, string namHoc)
        {
            ValidateKhoiNamHoc(khoiLop, namHoc);
            return _dal.GetDanhSach(khoiLop, namHoc);
        }

        public void SaveDanhSach(IEnumerable<ChuongTrinhHocDTO> danhSach)
        {
            if (danhSach == null)
                throw new ArgumentNullException(nameof(danhSach));

            List<ChuongTrinhHocDTO> items = danhSach.ToList();
            if (items.Count == 0)
                throw new ArgumentException("Danh mục môn học đang trống!");

            ValidateKhoiNamHoc(items[0].KhoiLop, items[0].NamHoc);
            if (items.Any(x => x.KhoiLop != items[0].KhoiLop || x.NamHoc != items[0].NamHoc))
                throw new ArgumentException("Danh sách chương trình phải thuộc cùng một khối và năm học!");

            _dal.SaveDanhSach(items);
        }

        private static void ValidateKhoiNamHoc(int khoiLop, string namHoc)
        {
            if (khoiLop < 6 || khoiLop > 9)
                throw new ArgumentException("Khối lớp phải từ 6 đến 9!");
            if (string.IsNullOrWhiteSpace(namHoc) || !Regex.IsMatch(namHoc, @"^\d{4}-\d{4}$"))
                throw new ArgumentException("Năm học phải có định dạng YYYY-YYYY!");

            string[] parts = namHoc.Split('-');
            if (int.Parse(parts[1]) != int.Parse(parts[0]) + 1)
                throw new ArgumentException("Hai năm trong năm học phải liên tiếp nhau!");
        }
    }
}
