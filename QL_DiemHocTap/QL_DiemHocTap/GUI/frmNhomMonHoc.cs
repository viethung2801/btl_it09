using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmNhomMonHoc : Form
    {
        private readonly NhomMonBLL _bll = new NhomMonBLL();
        private bool _isAdding = false;

        public frmNhomMonHoc()
        {
            InitializeComponent();
        }

        private void frmNhomMonHoc_Load(object sender, EventArgs e)
        {
            LoadData();
            SetControlState(false);
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = _bll.GetAll();
                dgvDanhSach.DataSource = dt;
                if (dgvDanhSach.Columns.Contains("MaNhomMon"))
                    dgvDanhSach.Columns["MaNhomMon"].HeaderText = "Mã Nhóm";
                if (dgvDanhSach.Columns.Contains("TenNhomMon"))
                    dgvDanhSach.Columns["TenNhomMon"].HeaderText = "Tên Nhóm Môn";
                if (dgvDanhSach.Columns.Contains("GhiChu"))
                    dgvDanhSach.Columns["GhiChu"].HeaderText = "Ghi Chú";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaNhom.Enabled = isEditing && _isAdding;
            txtTenNhom.Enabled = isEditing;
            txtGhiChu.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnXoa.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            dgvDanhSach.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtMaNhom.Clear();
            txtTenNhom.Clear();
            txtGhiChu.Clear();
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null && !_isAdding)
            {
                txtMaNhom.Text = dgvDanhSach.CurrentRow.Cells["MaNhomMon"].Value?.ToString();
                txtTenNhom.Text = dgvDanhSach.CurrentRow.Cells["TenNhomMon"].Value?.ToString();
                txtGhiChu.Text = dgvDanhSach.CurrentRow.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlState(true);
            txtMaNhom.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            _isAdding = false;
            SetControlState(true);
            txtTenNhom.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string ma = dgvDanhSach.CurrentRow.Cells["MaNhomMon"].Value.ToString();
            string ten = dgvDanhSach.CurrentRow.Cells["TenNhomMon"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhóm môn '{ten}' ({ma}) không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                NhomMonDTO dto = new NhomMonDTO(txtMaNhom.Text.Trim(), txtTenNhom.Text.Trim(), txtGhiChu.Text.Trim());
                if (_isAdding)
                {
                    _bll.Insert(dto);
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _bll.Update(dto);
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void frmNhomMonHoc_KeyDown(object sender, KeyEventArgs e)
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
