using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmMonHoc : Form
    {
        private readonly MonHocBLL _bll = new MonHocBLL();
        private readonly NhomMonBLL _nhomBll = new NhomMonBLL();
        private bool _isAdding = false;

        public frmMonHoc()
        {
            InitializeComponent();
        }

        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            LoadNhomMon();
            LoadData();
            SetControlState(false);
        }

        private void LoadNhomMon()
        {
            try
            {
                DataTable dt = _nhomBll.GetAll();
                cboNhomMon.DataSource = dt;
                cboNhomMon.DisplayMember = "TenNhomMon";
                cboNhomMon.ValueMember = "MaNhomMon";
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = _bll.GetAll();

                dgvDanhSach.DataSource = dt;
                if (dgvDanhSach.Columns.Contains("MaMonHoc"))
                    dgvDanhSach.Columns["MaMonHoc"].HeaderText = "Mã Môn";
                if (dgvDanhSach.Columns.Contains("TenMonHoc"))
                    dgvDanhSach.Columns["TenMonHoc"].HeaderText = "Tên Môn Học";
                if (dgvDanhSach.Columns.Contains("TenNhomMon"))
                    dgvDanhSach.Columns["TenNhomMon"].HeaderText = "Nhóm Môn";
                if (dgvDanhSach.Columns.Contains("MaNhomMon"))
                    dgvDanhSach.Columns["MaNhomMon"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaMon.Enabled = isEditing && _isAdding;
            txtTenMon.Enabled = isEditing;
            cboNhomMon.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnXoa.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            dgvDanhSach.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            if (cboNhomMon.Items.Count > 0) cboNhomMon.SelectedIndex = 0;
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null && !_isAdding)
            {
                txtMaMon.Text = dgvDanhSach.CurrentRow.Cells["MaMonHoc"].Value?.ToString();
                txtTenMon.Text = dgvDanhSach.CurrentRow.Cells["TenMonHoc"].Value?.ToString();
                cboNhomMon.SelectedValue = dgvDanhSach.CurrentRow.Cells["MaNhomMon"].Value?.ToString();
            }
        }

        private void cboLocKhoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isAdding)
            {
                LoadData();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlState(true);
            txtMaMon.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            _isAdding = false;
            SetControlState(true);
            txtTenMon.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string ma = dgvDanhSach.CurrentRow.Cells["MaMonHoc"].Value.ToString();
            string ten = dgvDanhSach.CurrentRow.Cells["TenMonHoc"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa môn học '{ten}' ({ma}) không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _bll.Delete(ma);
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MonHocDTO dto = new MonHocDTO
                {
                    MaMonHoc = txtMaMon.Text.Trim(),
                    TenMonHoc = txtTenMon.Text.Trim(),
                    MaNhomMon = cboNhomMon.SelectedValue?.ToString()
                };

                if (_isAdding)
                {
                    _bll.Insert(dto);
                    MessageBox.Show("Thêm mới môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _bll.Update(dto);
                    MessageBox.Show("Cập nhật môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMonHoc_KeyDown(object sender, KeyEventArgs e)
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
