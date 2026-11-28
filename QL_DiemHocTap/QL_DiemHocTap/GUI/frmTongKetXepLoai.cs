using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmTongKetXepLoai : Form
    {
        private readonly LopHocBLL _lopBll = new LopHocBLL();
        private readonly TongKetBLL _tongKetBll = new TongKetBLL();
        private DataTable _dtData = null;

        public frmTongKetXepLoai()
        {
            InitializeComponent();
        }

        private void frmTongKetXepLoai_Load(object sender, EventArgs e)
        {
            cboHocKy.SelectedIndex = 0;
            LoadLopHoc();
            LoadData();
        }

        private void LoadLopHoc()
        {
            try
            {
                DataTable dtLop = _lopBll.GetAll();
                cboLopHoc.DataSource = dtLop;
                cboLopHoc.DisplayMember = "TenLop";
                cboLopHoc.ValueMember = "MaLop";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLopHoc.SelectedItem != null && cboLopHoc.SelectedValue != null)
            {
                DataRowView row = cboLopHoc.SelectedItem as DataRowView;
                if (row != null)
                {
                    txtNamHoc.Text = row["NamHoc"].ToString();
                }
                LoadData();
            }
        }

        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnTaiDanhSach_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            if (cboLopHoc.SelectedValue == null) return;
            string maLop = cboLopHoc.SelectedValue.ToString();
            int hocKy = cboHocKy.SelectedIndex + 1;
            string namHoc = txtNamHoc.Text.Trim();

            try
            {
                _dtData = _tongKetBll.GetDanhSachTongKetLop(maLop, hocKy, namHoc);
                dgvTongKet.DataSource = _dtData;

                SetupGridViewColumns();
                CapNhatThongKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng tổng kết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGridViewColumns()
        {
            if (dgvTongKet.Columns.Contains("MaHocSinh"))
            {
                dgvTongKet.Columns["MaHocSinh"].HeaderText = "Mã HS";
                dgvTongKet.Columns["MaHocSinh"].ReadOnly = true;
                dgvTongKet.Columns["MaHocSinh"].Width = 85;
            }
            if (dgvTongKet.Columns.Contains("HoTen"))
            {
                dgvTongKet.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvTongKet.Columns["HoTen"].ReadOnly = true;
                dgvTongKet.Columns["HoTen"].Width = 180;
            }
            if (dgvTongKet.Columns.Contains("NgaySinh"))
            {
                dgvTongKet.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                dgvTongKet.Columns["NgaySinh"].ReadOnly = true;
                dgvTongKet.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvTongKet.Columns["NgaySinh"].Width = 95;
            }
            if (dgvTongKet.Columns.Contains("GioiTinhText"))
            {
                dgvTongKet.Columns["GioiTinhText"].HeaderText = "Giới Tính";
                dgvTongKet.Columns["GioiTinhText"].ReadOnly = true;
                dgvTongKet.Columns["GioiTinhText"].Width = 70;
            }
            if (dgvTongKet.Columns.Contains("HanhKiem"))
            {
                dgvTongKet.Columns["HanhKiem"].HeaderText = "Hạnh Kiểm (Click sửa)";
                dgvTongKet.Columns["HanhKiem"].ReadOnly = false;
                dgvTongKet.Columns["HanhKiem"].DefaultCellStyle.BackColor = Color.LightYellow;
                dgvTongKet.Columns["HanhKiem"].Width = 130;
            }
            if (dgvTongKet.Columns.Contains("DiemTB"))
            {
                dgvTongKet.Columns["DiemTB"].HeaderText = "Điểm TB Chung";
                dgvTongKet.Columns["DiemTB"].ReadOnly = true;
                dgvTongKet.Columns["DiemTB"].DefaultCellStyle.Format = "0.0";
                dgvTongKet.Columns["DiemTB"].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
                dgvTongKet.Columns["DiemTB"].Width = 110;
            }
            if (dgvTongKet.Columns.Contains("HocLuc"))
            {
                dgvTongKet.Columns["HocLuc"].HeaderText = "Học Lực";
                dgvTongKet.Columns["HocLuc"].ReadOnly = true;
                dgvTongKet.Columns["HocLuc"].Width = 100;
            }
            if (dgvTongKet.Columns.Contains("XepLoai"))
            {
                dgvTongKet.Columns["XepLoai"].HeaderText = "Danh Hiệu Thi Đua";
                dgvTongKet.Columns["XepLoai"].ReadOnly = true;
                dgvTongKet.Columns["XepLoai"].Width = 140;
            }
        }

        private void btnTinhTongKet_Click(object sender, EventArgs e)
        {
            if (_dtData == null || _dtData.Rows.Count == 0)
            {
                MessageBox.Show("Lớp này hiện chưa có học sinh nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maLop = cboLopHoc.SelectedValue.ToString();
            int hocKy = cboHocKy.SelectedIndex + 1;
            string namHoc = txtNamHoc.Text.Trim();
            try
            {
                _dtData = _tongKetBll.TinhTongKetLop(maLop, hocKy, namHoc);
                dgvTongKet.DataSource = _dtData;
                SetupGridViewColumns();

                int countCalculated = 0;
                foreach (DataRow row in _dtData.Rows)
                {
                    if (Convert.ToInt32(row["SoMonCoDiem"]) > 0) countCalculated++;
                }

                if (dgvTongKet.Columns.Contains("DiemThapNhat")) dgvTongKet.Columns["DiemThapNhat"].Visible = false;
                if (dgvTongKet.Columns.Contains("SoMonCoDiem")) dgvTongKet.Columns["SoMonCoDiem"].Visible = false;
                if (dgvTongKet.Columns.Contains("SoMonTrongChuongTrinh")) dgvTongKet.Columns["SoMonTrongChuongTrinh"].Visible = false;
                dgvTongKet.Refresh();
                CapNhatThongKe();
                MessageBox.Show($"Đã tính toán xong kết quả học tập cho {countCalculated} học sinh có điểm!\nNhấn nút 'Lưu kết quả' (Ctrl+S) để lưu trữ vào CSDL.", "Tính toán hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính tổng kết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuuXepLoai_Click(object sender, EventArgs e)
        {
            if (_dtData == null || _dtData.Rows.Count == 0) return;

            string maLop = cboLopHoc.SelectedValue.ToString();
            int hocKy = cboHocKy.SelectedIndex + 1;
            string namHoc = txtNamHoc.Text.Trim();

            try
            {
                int countSaved = 0;
                foreach (DataRow r in _dtData.Rows)
                {
                    string maHS = r["MaHocSinh"].ToString();
                    string hanhKiem = r["HanhKiem"] != DBNull.Value ? r["HanhKiem"].ToString() : "Tốt";
                    double? dtb = r["DiemTB"] != DBNull.Value ? (double?)Convert.ToDouble(r["DiemTB"]) : null;
                    string hocLuc = r["HocLuc"] != DBNull.Value ? r["HocLuc"].ToString() : null;
                    string xepLoai = r["XepLoai"] != DBNull.Value ? r["XepLoai"].ToString() : null;

                    TongKetDTO dto = new TongKetDTO
                    {
                        MaHocSinh = maHS,
                        MaLop = maLop,
                        HocKy = hocKy,
                        NamHoc = namHoc,
                        HanhKiem = hanhKiem,
                        DiemTB = dtb,
                        HocLuc = hocLuc,
                        XepLoai = xepLoai
                    };

                    _tongKetBll.LuuXepLoai(dto);
                    countSaved++;
                }

                MessageBox.Show($"Đã lưu kết quả xếp loại cuối kỳ của {countSaved} học sinh vào CSDL thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu kết quả xếp loại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatThongKe()
        {
            if (_dtData == null)
            {
                lblThongKe.Text = "Sĩ số: 0";
                return;
            }

            int siSo = _dtData.Rows.Count;
            int gioi = 0, kha = 0, tb = 0, yeuKem = 0;

            foreach (DataRow r in _dtData.Rows)
            {
                string hl = r["HocLuc"] != DBNull.Value ? r["HocLuc"].ToString() : "";
                if (hl == "Giỏi") gioi++;
                else if (hl == "Khá") kha++;
                else if (hl == "Trung bình") tb++;
                else if (hl == "Yếu" || hl == "Kém") yeuKem++;
            }

            lblThongKe.Text = $"Sĩ số: {siSo} | Giỏi: {gioi} | Khá: {kha} | Trung bình: {tb} | Yếu/Kém: {yeuKem}";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTongKetXepLoai_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnLuuXepLoai.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                btnTaiDanhSach.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
            }
        }
    }
}
