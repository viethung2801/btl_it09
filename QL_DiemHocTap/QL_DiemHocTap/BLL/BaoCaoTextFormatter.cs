using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace QL_DiemHocTap.BLL
{
    public sealed class BaoCaoTextContent
    {
        public string Context { get; set; }
        public string Body { get; set; }
    }

    public static class BaoCaoTextFormatter
    {
        private const int MaxParameterLength = 58000;
        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static BaoCaoTextContent Format(DataTable table)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            if (table.Rows.Count == 0) throw new ArgumentException("Báo cáo không có dữ liệu.", nameof(table));

            BaoCaoTextContent content;
            switch (table.TableName)
            {
                case "BangDiemMonHoc":
                    content = FormatBangDiemMonHoc(table);
                    break;
                case "TongKetLop":
                    content = FormatTongKetLop(table);
                    break;
                case "PhieuKetQuaHocSinh":
                    content = FormatPhieuKetQuaHocSinh(table);
                    break;
                default:
                    throw new ArgumentException("Không hỗ trợ dữ liệu báo cáo " + table.TableName + ".", nameof(table));
            }

            if (content.Context.Length > MaxParameterLength || content.Body.Length > MaxParameterLength)
                throw new InvalidOperationException("Dữ liệu báo cáo quá lớn. Hãy thu hẹp phạm vi trước khi xem báo cáo.");
            return content;
        }

        private static BaoCaoTextContent FormatBangDiemMonHoc(DataTable table)
        {
            DataRow first = table.Rows[0];
            string context = string.Format(
                "Lớp: {0}    Môn: {1}    Học kỳ: {2}    Năm học: {3}",
                Value(first, "TenLop"), Value(first, "TenMonHoc"), Value(first, "HocKy"), Value(first, "NamHoc"));

            string header = Row(
                Col("STT", 4), Col("MÃ HS", 11), Col("HỌ VÀ TÊN", 27), Col("LOẠI ĐIỂM", 19),
                Col("HS", 4, true), Col("ĐIỂM", 7, true), Col("NGÀY KT", 12), Col("ĐTB", 7, true));
            StringBuilder body = StartTable(header);
            string previousStudent = null;
            int studentIndex = 0;

            foreach (DataRow row in table.Rows)
            {
                string studentId = Value(row, "MaHocSinh");
                bool firstScore = !string.Equals(previousStudent, studentId, StringComparison.Ordinal);
                if (firstScore)
                {
                    studentIndex++;
                    previousStudent = studentId;
                }

                body.AppendLine(Row(
                    Col(firstScore ? studentIndex.ToString(VietnameseCulture) : string.Empty, 4, true),
                    Col(firstScore ? studentId : string.Empty, 11),
                    Col(firstScore ? Value(row, "HoTen") : string.Empty, 27),
                    Col(Value(row, "TenLoaiDiem"), 19),
                    Col(Number(row, "HeSo"), 4, true),
                    Col(Number(row, "DiemSo"), 7, true),
                    Col(Date(row, "NgayKiemTra"), 12),
                    Col(firstScore ? Number(row, "DiemTBMon") : string.Empty, 7, true)));
            }

            body.AppendLine(new string('-', header.Length));
            body.Append("Tổng số học sinh: ").Append(studentIndex.ToString(VietnameseCulture));
            return new BaoCaoTextContent { Context = context, Body = body.ToString() };
        }

        private static BaoCaoTextContent FormatTongKetLop(DataTable table)
        {
            DataRow first = table.Rows[0];
            string context = string.Format(
                "Lớp: {0}    Khối: {1}    Học kỳ: {2}    Năm học: {3}",
                Value(first, "TenLop"), Value(first, "KhoiLop"), Value(first, "HocKy"), Value(first, "NamHoc"));

            string header = Row(
                Col("STT", 4), Col("MÃ HS", 11), Col("HỌ VÀ TÊN", 23), Col("GT", 4),
                Col("HẠNH KIỂM", 10), Col("ĐTB", 7, true), Col("HỌC LỰC", 10), Col("XẾP LOẠI", 10));
            StringBuilder body = StartTable(header);
            int index = 0;
            foreach (DataRow row in table.Rows)
            {
                index++;
                body.AppendLine(Row(
                    Col(index.ToString(VietnameseCulture), 4, true),
                    Col(Value(row, "MaHocSinh"), 11),
                    Col(Value(row, "HoTen"), 23),
                    Col(Value(row, "GioiTinhText"), 4),
                    Col(Value(row, "HanhKiem"), 10),
                    Col(Number(row, "DiemTB"), 7, true),
                    Col(Value(row, "HocLuc"), 10),
                    Col(Value(row, "XepLoai"), 10)));
            }

            body.AppendLine(new string('-', header.Length));
            body.Append("Tổng số học sinh: ").Append(index.ToString(VietnameseCulture));
            return new BaoCaoTextContent { Context = context, Body = body.ToString() };
        }

        private static BaoCaoTextContent FormatPhieuKetQuaHocSinh(DataTable table)
        {
            DataRow first = table.Rows[0];
            string context = string.Join(Environment.NewLine, new[]
            {
                string.Format("Học sinh: {0} ({1})    Ngày sinh: {2}    Giới tính: {3}",
                    Value(first, "HoTen"), Value(first, "MaHocSinh"), Date(first, "NgaySinh"), Value(first, "GioiTinhText")),
                string.Format("Lớp: {0}    Học kỳ: {1}    Năm học: {2}",
                    Value(first, "TenLop"), Value(first, "HocKy"), Value(first, "NamHoc"))
            });

            string header = Row(
                Col("STT", 4), Col("MÃ MÔN", 12), Col("TÊN MÔN HỌC", 31),
                Col("SỐ ĐIỂM", 10, true), Col("ĐTB MÔN", 10, true));
            StringBuilder body = StartTable(header);
            int index = 0;
            foreach (DataRow row in table.Rows)
            {
                index++;
                body.AppendLine(Row(
                    Col(index.ToString(VietnameseCulture), 4, true),
                    Col(Value(row, "MaMonHoc"), 12),
                    Col(Value(row, "TenMonHoc"), 31),
                    Col(Value(row, "SoDauDiem"), 10, true),
                    Col(Number(row, "DiemTBMon"), 10, true)));
            }

            body.AppendLine(new string('-', header.Length));
            body.AppendLine(string.Format("Hạnh kiểm: {0}    Điểm trung bình: {1}", Value(first, "HanhKiem"), Number(first, "DiemTB")));
            body.Append(string.Format("Học lực: {0}    Xếp loại: {1}", Value(first, "HocLuc"), Value(first, "XepLoai")));
            return new BaoCaoTextContent { Context = context, Body = body.ToString() };
        }

        private static StringBuilder StartTable(string header)
        {
            StringBuilder result = new StringBuilder();
            result.AppendLine(header);
            result.AppendLine(new string('-', header.Length));
            return result;
        }

        private static string Row(params string[] columns)
        {
            return string.Join(" ", columns);
        }

        private static string Col(string value, int width, bool alignRight = false)
        {
            string clean = (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
            if (clean.Length > width) clean = clean.Substring(0, Math.Max(1, width - 1)) + "…";
            return alignRight ? clean.PadLeft(width) : clean.PadRight(width);
        }

        private static string Value(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row.IsNull(column)) return string.Empty;
            return Convert.ToString(row[column], VietnameseCulture).Trim();
        }

        private static string Number(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row.IsNull(column)) return string.Empty;
            return Convert.ToDecimal(row[column], VietnameseCulture).ToString("0.##", VietnameseCulture);
        }

        private static string Date(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row.IsNull(column)) return string.Empty;
            return Convert.ToDateTime(row[column], VietnameseCulture).ToString("dd/MM/yyyy", VietnameseCulture);
        }
    }
}
