using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmHocSinh : Form
    {
        private readonly HocSinhBLL _bll = new HocSinhBLL();
        private readonly LopHocBLL _lopBll = new LopHocBLL();
        private bool _isAdding = false;
        private DataTable _dtSource = null;

        public frmHocSinh()
        {
            InitializeComponent();
        }

        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            LoadLopHoc();
            LoadData();
            SetControlState(false);
        }

        private void LoadLopHoc()
        {
            try
            {
                DataTable dt = _lopBll.GetAll();
                cboLopHoc.DataSource = dt;
                cboLopHoc.DisplayMember = "TenLop";
                cboLopHoc.ValueMember = "MaLop";

                // Combo lọc lớp
                DataTable dtLoc = dt.Copy();
                DataRow rAll = dtLoc.NewRow();
                rAll["MaLop"] = "";
                rAll["TenLop"] = "-- Tất cả lớp --";
                dtLoc.Rows.InsertAt(rAll, 0);
                cboLocLop.DataSource = dtLoc;
                cboLocLop.DisplayMember = "TenLop";
                cboLocLop.ValueMember = "MaLop";
                cboLocLop.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                string maLop = cboLocLop.SelectedValue?.ToString();
                if (!string.IsNullOrEmpty(maLop))
                {
                    _dtSource = _bll.GetByLop(maLop);
                }
                else
                {
                    _dtSource = _bll.GetAll();
                }

                ApplyFilter();

                if (dgvDanhSach.Columns.Contains("MaHocSinh"))
                    dgvDanhSach.Columns["MaHocSinh"].HeaderText = "Mã HS";
                if (dgvDanhSach.Columns.Contains("HoTen"))
                    dgvDanhSach.Columns["HoTen"].HeaderText = "Họ và Tên";
                if (dgvDanhSach.Columns.Contains("NgaySinh"))
                {
                    dgvDanhSach.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    dgvDanhSach.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvDanhSach.Columns.Contains("GioiTinhText"))
                    dgvDanhSach.Columns["GioiTinhText"].HeaderText = "Giới Tính";
                if (dgvDanhSach.Columns.Contains("DiaChi"))
                    dgvDanhSach.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                if (dgvDanhSach.Columns.Contains("DienThoai"))
                    dgvDanhSach.Columns["DienThoai"].HeaderText = "Điện Thoại";
                if (dgvDanhSach.Columns.Contains("TenLop"))
                    dgvDanhSach.Columns["TenLop"].HeaderText = "Lớp";
                if (dgvDanhSach.Columns.Contains("NamHoc"))
                    dgvDanhSach.Columns["NamHoc"].HeaderText = "Năm Học";

                if (dgvDanhSach.Columns.Contains("GioiTinh"))
                    dgvDanhSach.Columns["GioiTinh"].Visible = false;
                if (dgvDanhSach.Columns.Contains("MaLop"))
                    dgvDanhSach.Columns["MaLop"].Visible = false;
                if (dgvDanhSach.Columns.Contains("KhoiLop"))
                    dgvDanhSach.Columns["KhoiLop"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách học sinh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            if (_dtSource == null) return;
            string keyword = txtTimKiem.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(keyword))
            {
                dgvDanhSach.DataSource = _dtSource;
            }
            else
            {
                DataView dv = _dtSource.DefaultView;
                dv.RowFilter = $"MaHocSinh LIKE '%{keyword}%' OR HoTen LIKE '%{keyword}%'";
                dgvDanhSach.DataSource = dv;
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaHS.Enabled = isEditing && _isAdding;
            txtHoTen.Enabled = isEditing;
            dtpNgaySinh.Enabled = isEditing;
            radNam.Enabled = isEditing;
            radNu.Enabled = isEditing;
            txtDiaChi.Enabled = isEditing;
            txtDienThoai.Enabled = isEditing;
            cboLopHoc.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnXoa.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnChuyenLop.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            dgvDanhSach.Enabled = !isEditing;
            cboLocLop.Enabled = !isEditing;
            txtTimKiem.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtMaHS.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Today.AddYears(-12);
            radNam.Checked = true;
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            if (cboLopHoc.Items.Count > 0) cboLopHoc.SelectedIndex = 0;
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null && !_isAdding)
            {
                txtMaHS.Text = dgvDanhSach.CurrentRow.Cells["MaHocSinh"].Value?.ToString();
                txtHoTen.Text = dgvDanhSach.CurrentRow.Cells["HoTen"].Value?.ToString();
                if (dgvDanhSach.CurrentRow.Cells["NgaySinh"].Value != null)
                {
                    dtpNgaySinh.Value = Convert.ToDateTime(dgvDanhSach.CurrentRow.Cells["NgaySinh"].Value);
                }
                if (dgvDanhSach.CurrentRow.Cells["GioiTinh"].Value != null)
                {
                    bool gt = Convert.ToBoolean(dgvDanhSach.CurrentRow.Cells["GioiTinh"].Value);
                    radNam.Checked = gt;
                    radNu.Checked = !gt;
                }
                txtDiaChi.Text = dgvDanhSach.CurrentRow.Cells["DiaChi"].Value?.ToString();
                txtDienThoai.Text = dgvDanhSach.CurrentRow.Cells["DienThoai"].Value?.ToString();
                cboLopHoc.SelectedValue = dgvDanhSach.CurrentRow.Cells["MaLop"].Value?.ToString();
            }
        }

        private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isAdding)
            {
                LoadData();
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlState(true);
            txtMaHS.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            _isAdding = false;
            SetControlState(true);
            txtHoTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string ma = dgvDanhSach.CurrentRow.Cells["MaHocSinh"].Value.ToString();
            string ten = dgvDanhSach.CurrentRow.Cells["HoTen"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa học sinh '{ten}' ({ma}) không?\n(Lưu ý: Toàn bộ điểm và xếp loại liên quan sẽ được xóa sạch trong CSDL)", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _bll.Delete(ma);
                    MessageBox.Show("Xóa học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                HocSinhDTO dto = new HocSinhDTO
                {
                    MaHocSinh = txtMaHS.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = radNam.Checked,
                    DiaChi = txtDiaChi.Text.Trim(),
                    DienThoai = txtDienThoai.Text.Trim(),
                    MaLop = cboLopHoc.SelectedValue?.ToString()
                };

                if (_isAdding)
                {
                    _bll.Insert(dto);
                    MessageBox.Show("Thêm mới học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _bll.Update(dto);
                    MessageBox.Show("Cập nhật học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                _isAdding = false;
                LoadData();
                SetControlState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            SetControlState(false);
            dgvDanhSach_SelectionChanged(null, null);
        }

        private void btnChuyenLop_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string maHS = dgvDanhSach.CurrentRow.Cells["MaHocSinh"].Value.ToString();
            string tenHS = dgvDanhSach.CurrentRow.Cells["HoTen"].Value.ToString();
            string lopCu = dgvDanhSach.CurrentRow.Cells["TenLop"].Value.ToString();

            Form f = new Form();
            f.Text = $"Chuyển lớp cho học sinh: {tenHS}";
            f.Size = new System.Drawing.Size(350, 160);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;

            Label lbl = new Label { Text = $"Chọn lớp chuyển đến (Hiện tại: {lopCu}):", Top = 20, Left = 20, Width = 300 };
            ComboBox cbo = new ComboBox { Top = 45, Left = 20, Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
            cbo.DataSource = _lopBll.GetAll();
            cbo.DisplayMember = "TenLop";
            cbo.ValueMember = "MaLop";

            Button btnXacNhan = new Button { Text = "Xác nhận", Top = 80, Left = 130, Width = 85, DialogResult = DialogResult.OK };
            Button btnHuyBo = new Button { Text = "Hủy bỏ", Top = 80, Left = 225, Width = 85, DialogResult = DialogResult.Cancel };

            f.Controls.AddRange(new Control[] { lbl, cbo, btnXacNhan, btnHuyBo });
            f.AcceptButton = btnXacNhan;
            f.CancelButton = btnHuyBo;

            if (f.ShowDialog() == DialogResult.OK)
            {
                string lopMoi = cbo.SelectedValue?.ToString();
                try
                {
                    _bll.ChuyenLop(maHS, lopMoi);
                    MessageBox.Show($"Đã chuyển học sinh {tenHS} sang lớp mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chuyển lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmHocSinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N && btnThem.Enabled)
            {
                btnThem.PerformClick();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.E && btnSua.Enabled)
            {
                btnSua.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete && btnXoa.Enabled)
            {
                btnXoa.PerformClick();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.S && btnLuu.Enabled)
            {
                btnLuu.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (btnHuy.Enabled)
                    btnHuy.PerformClick();
                else
                    this.Close();
                e.Handled = true;
            }
        }
    }
}
