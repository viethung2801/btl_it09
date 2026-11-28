using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmLoaiDiem : Form
    {
        private readonly LoaiDiemBLL _bll = new LoaiDiemBLL();
        private bool _isAdding = false;

        public frmLoaiDiem()
        {
            InitializeComponent();
        }

        private void frmLoaiDiem_Load(object sender, EventArgs e)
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
                if (dgvDanhSach.Columns.Contains("MaLoaiDiem"))
                    dgvDanhSach.Columns["MaLoaiDiem"].HeaderText = "Mã Loại";
                if (dgvDanhSach.Columns.Contains("TenLoaiDiem"))
                    dgvDanhSach.Columns["TenLoaiDiem"].HeaderText = "Tên Loại Điểm";
                if (dgvDanhSach.Columns.Contains("HeSo"))
                    dgvDanhSach.Columns["HeSo"].HeaderText = "Hệ Số";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaLoai.Enabled = isEditing && _isAdding;
            txtTenLoai.Enabled = isEditing;
            numHeSo.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnXoa.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            dgvDanhSach.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            numHeSo.Value = 1.0M;
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null && !_isAdding)
            {
                txtMaLoai.Text = dgvDanhSach.CurrentRow.Cells["MaLoaiDiem"].Value?.ToString();
                txtTenLoai.Text = dgvDanhSach.CurrentRow.Cells["TenLoaiDiem"].Value?.ToString();
                if (dgvDanhSach.CurrentRow.Cells["HeSo"].Value != null)
                {
                    numHeSo.Value = Convert.ToDecimal(dgvDanhSach.CurrentRow.Cells["HeSo"].Value);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            ClearInputs();
            SetControlState(true);
            txtMaLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            _isAdding = false;
            SetControlState(true);
            txtTenLoai.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string ma = dgvDanhSach.CurrentRow.Cells["MaLoaiDiem"].Value.ToString();
            string ten = dgvDanhSach.CurrentRow.Cells["TenLoaiDiem"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa loại điểm '{ten}' ({ma}) không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                LoaiDiemDTO dto = new LoaiDiemDTO(txtMaLoai.Text.Trim(), txtTenLoai.Text.Trim(), (double)numHeSo.Value);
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

        private void frmLoaiDiem_KeyDown(object sender, KeyEventArgs e)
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
