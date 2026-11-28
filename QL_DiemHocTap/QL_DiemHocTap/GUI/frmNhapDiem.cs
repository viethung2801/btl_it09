using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmNhapDiem : Form
    {
        private readonly LopHocBLL _lopBll = new LopHocBLL();
        private readonly MonHocBLL _monBll = new MonHocBLL();
        private readonly HocSinhBLL _hsBll = new HocSinhBLL();
        private readonly LoaiDiemBLL _loaiDiemBll = new LoaiDiemBLL();
        private readonly DiemBLL _diemBll = new DiemBLL();
        private readonly TongKetBLL _tongKetBll = new TongKetBLL();

        private string _selectedMaHS = null;
        private int? _editingMaDiem = null;

        public frmNhapDiem()
        {
            InitializeComponent();
        }

        private void frmNhapDiem_Load(object sender, EventArgs e)
        {
            LoadCombos();
            cboHocKy.SelectedIndex = 0;
            LoadHocSinhList();
        }

        private void LoadCombos()
        {
            try
            {
                // Lớp học
                DataTable dtLop = _lopBll.GetAll();
                cboLopHoc.DataSource = dtLop;
                cboLopHoc.DisplayMember = "TenLop";
                cboLopHoc.ValueMember = "MaLop";

                // Loại điểm
                DataTable dtLoai = _loaiDiemBll.GetAll();
                cboLoaiDiem.DataSource = dtLoai;
                cboLoaiDiem.DisplayMember = "TenLoaiDiem";
                cboLoaiDiem.ValueMember = "MaLoaiDiem";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLopHoc.SelectedItem != null && cboLopHoc.SelectedValue != null)
            {
                DataRowView row = cboLopHoc.SelectedItem as DataRowView;
                if (row != null)
                {
                    int khoi = Convert.ToInt32(row["KhoiLop"]);
                    string namHoc = row["NamHoc"].ToString();
                    txtNamHoc.Text = namHoc;

                    // Môn học phụ thuộc đồng thời vào khối và năm học của lớp.
                    DataTable dtMon = _monBll.GetByKhoiVaNamHoc(khoi, namHoc);
                    cboMonHoc.DataSource = dtMon;
                    cboMonHoc.DisplayMember = "TenMonHoc";
                    cboMonHoc.ValueMember = "MaMonHoc";
                    SetScoreInputEnabled(dtMon.Rows.Count > 0);
                    if (dtMon.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            $"Chưa cấu hình chương trình học cho khối {khoi}, năm học {namHoc}.\n" +
                            "Hãy mở Danh mục > Chương trình học theo năm để chọn môn học.",
                            "Thiếu chương trình học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                CancelEditMode();
                LoadHocSinhList();
            }
        }

        private void SetScoreInputEnabled(bool enabled)
        {
            cboLoaiDiem.Enabled = enabled;
            txtDiemSo.Enabled = enabled;
            dtpNgayKiemTra.Enabled = enabled;
            btnLuuDiem.Enabled = enabled;
            btnSuaDiem.Enabled = enabled;
            btnXoaDiem.Enabled = enabled;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadScoresForSelectedStudent();
        }

        private void btnTaiDanhSach_Click(object sender, EventArgs e)
        {
            LoadHocSinhList();
        }

        private void LoadHocSinhList()
        {
            string maLop = cboLopHoc.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maLop)) return;

            try
            {
                DataTable dt = _hsBll.GetByLop(maLop);
                dgvHocSinh.DataSource = dt;

                if (dgvHocSinh.Columns.Contains("MaHocSinh"))
                    dgvHocSinh.Columns["MaHocSinh"].HeaderText = "Mã HS";
                if (dgvHocSinh.Columns.Contains("HoTen"))
                    dgvHocSinh.Columns["HoTen"].HeaderText = "Họ và Tên";
                if (dgvHocSinh.Columns.Contains("NgaySinh"))
                {
                    dgvHocSinh.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    dgvHocSinh.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // Ẩn các cột thừa
                string[] hideCols = { "GioiTinh", "GioiTinhText", "DiaChi", "DienThoai", "MaLop", "TenLop", "KhoiLop", "NamHoc" };
                foreach (string col in hideCols)
                {
                    if (dgvHocSinh.Columns.Contains(col))
                        dgvHocSinh.Columns[col].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải học sinh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHocSinh_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHocSinh.CurrentRow != null)
            {
                _selectedMaHS = dgvHocSinh.CurrentRow.Cells["MaHocSinh"].Value?.ToString();
                string ten = dgvHocSinh.CurrentRow.Cells["HoTen"].Value?.ToString();
                lblTenHocSinh.Text = $"{ten} ({_selectedMaHS})";
                LoadScoresForSelectedStudent();
            }
            else
            {
                _selectedMaHS = null;
                lblTenHocSinh.Text = "(Chưa chọn HS)";
                dgvDiemChiTiet.DataSource = null;
                lblDiemTB.Text = "---";
            }
        }

        private void LoadScoresForSelectedStudent()
        {
            if (string.IsNullOrEmpty(_selectedMaHS) || cboMonHoc.SelectedValue == null)
            {
                dgvDiemChiTiet.DataSource = null;
                lblDiemTB.Text = "---";
                return;
            }

            string maMon = cboMonHoc.SelectedValue.ToString();
            int hocKy = cboHocKy.SelectedIndex + 1;
            string namHoc = txtNamHoc.Text.Trim();

            try
            {
                DataTable dt = _diemBll.GetByHocSinhMonHocKy(_selectedMaHS, maMon, hocKy, namHoc);
                dgvDiemChiTiet.DataSource = dt;

                if (dgvDiemChiTiet.Columns.Contains("MaDiem"))
                    dgvDiemChiTiet.Columns["MaDiem"].Visible = false;
                if (dgvDiemChiTiet.Columns.Contains("MaHocSinh"))
                    dgvDiemChiTiet.Columns["MaHocSinh"].Visible = false;
                if (dgvDiemChiTiet.Columns.Contains("MaMonHoc"))
                    dgvDiemChiTiet.Columns["MaMonHoc"].Visible = false;
                if (dgvDiemChiTiet.Columns.Contains("MaLoaiDiem"))
                    dgvDiemChiTiet.Columns["MaLoaiDiem"].Visible = false;
                if (dgvDiemChiTiet.Columns.Contains("HocKy"))
                    dgvDiemChiTiet.Columns["HocKy"].Visible = false;
                if (dgvDiemChiTiet.Columns.Contains("NamHoc"))
                    dgvDiemChiTiet.Columns["NamHoc"].Visible = false;

                if (dgvDiemChiTiet.Columns.Contains("TenLoaiDiem"))
                    dgvDiemChiTiet.Columns["TenLoaiDiem"].HeaderText = "Loại Điểm";
                if (dgvDiemChiTiet.Columns.Contains("HeSo"))
                    dgvDiemChiTiet.Columns["HeSo"].HeaderText = "Hệ Số";
                if (dgvDiemChiTiet.Columns.Contains("DiemSo"))
                    dgvDiemChiTiet.Columns["DiemSo"].HeaderText = "Điểm Số";
                if (dgvDiemChiTiet.Columns.Contains("NgayKiemTra"))
                {
                    dgvDiemChiTiet.Columns["NgayKiemTra"].HeaderText = "Ngày Kiểm Tra";
                    dgvDiemChiTiet.Columns["NgayKiemTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // Tính điểm trung bình môn
                DataTable dtTB = _tongKetBll.TinhDiemTBMonHocSinh(_selectedMaHS, maMon, hocKy, namHoc);
                if (dtTB != null && dtTB.Rows.Count > 0 && dtTB.Rows[0]["DiemTBMon"] != DBNull.Value)
                {
                    lblDiemTB.Text = Convert.ToDouble(dtTB.Rows[0]["DiemTBMon"]).ToString("0.0");
                }
                else
                {
                    lblDiemTB.Text = "Chưa có";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp điểm chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaHS))
            {
                MessageBox.Show("Vui lòng chọn học sinh từ danh sách bên trái!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDiemSo.Text.Trim(), out double diem) || diem < 0.0 || diem > 10.0)
            {
                MessageBox.Show("Điểm số không hợp lệ! Vui lòng nhập số thực từ 0.0 đến 10.0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemSo.Focus();
                txtDiemSo.SelectAll();
                return;
            }

            try
            {
                DiemDTO dto = new DiemDTO
                {
                    MaHocSinh = _selectedMaHS,
                    MaMonHoc = cboMonHoc.SelectedValue.ToString(),
                    MaLoaiDiem = cboLoaiDiem.SelectedValue.ToString(),
                    HocKy = cboHocKy.SelectedIndex + 1,
                    NamHoc = txtNamHoc.Text.Trim(),
                    DiemSo = Math.Round(diem, 1),
                    NgayKiemTra = dtpNgayKiemTra.Value
                };

                if (_editingMaDiem.HasValue)
                {
                    _diemBll.Update(_editingMaDiem.Value, dto.MaLoaiDiem, dto.DiemSo, dto.NgayKiemTra);
                }
                else
                {
                    _diemBll.Insert(dto);
                }
                txtDiemSo.Clear();
                CancelEditMode();
                LoadScoresForSelectedStudent();
                txtDiemSo.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu điểm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaDiem_Click(object sender, EventArgs e)
        {
            if (_editingMaDiem.HasValue)
            {
                CancelEditMode();
                return;
            }

            if (dgvDiemChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đầu điểm cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvDiemChiTiet.CurrentRow;
            _editingMaDiem = Convert.ToInt32(row.Cells["MaDiem"].Value);
            cboLoaiDiem.SelectedValue = row.Cells["MaLoaiDiem"].Value.ToString();
            txtDiemSo.Text = Convert.ToDouble(row.Cells["DiemSo"].Value).ToString("0.0");
            if (row.Cells["NgayKiemTra"].Value != DBNull.Value)
                dtpNgayKiemTra.Value = Convert.ToDateTime(row.Cells["NgayKiemTra"].Value);

            cboLopHoc.Enabled = false;
            cboMonHoc.Enabled = false;
            cboHocKy.Enabled = false;
            dgvHocSinh.Enabled = false;
            btnLuuDiem.Text = "&Cập nhật (Ctrl+S)";
            btnSuaDiem.Text = "&Hủy sửa (Esc)";
            txtDiemSo.Focus();
            txtDiemSo.SelectAll();
        }

        private void CancelEditMode()
        {
            _editingMaDiem = null;
            txtDiemSo.Clear();
            cboLopHoc.Enabled = true;
            cboMonHoc.Enabled = cboMonHoc.Items.Count > 0;
            cboHocKy.Enabled = true;
            dgvHocSinh.Enabled = true;
            btnLuuDiem.Text = "&Lưu điểm (Ctrl+S)";
            btnSuaDiem.Text = "&Sửa điểm (Ctrl+E)";
        }

        private void btnXoaDiem_Click(object sender, EventArgs e)
        {
            if (dgvDiemChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đầu điểm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDiem = Convert.ToInt32(dgvDiemChiTiet.CurrentRow.Cells["MaDiem"].Value);
            string loai = dgvDiemChiTiet.CurrentRow.Cells["TenLoaiDiem"].Value.ToString();
            string diem = dgvDiemChiTiet.CurrentRow.Cells["DiemSo"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa điểm {loai}: {diem} không?", "Xác nhận xóa điểm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _diemBll.Delete(maDiem);
                    CancelEditMode();
                    LoadScoresForSelectedStudent();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa điểm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtDiemSo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLuuDiem.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNhapDiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnLuuDiem.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete && dgvDiemChiTiet.Focused)
            {
                btnXoaDiem.PerformClick();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.E)
            {
                if (_editingMaDiem.HasValue) CancelEditMode();
                else btnSuaDiem.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                btnTaiDanhSach.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_editingMaDiem.HasValue) CancelEditMode();
                else this.Close();
                e.Handled = true;
            }
        }
    }
}
