using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmLopHoc : Form
    {
        private readonly LopHocBLL _bll = new LopHocBLL();
        private bool _isAdding = false;

        public frmLopHoc()
        {
            InitializeComponent();
        }

        private void frmLopHoc_Load(object sender, EventArgs e)
        {
            cboLocKhoi.SelectedIndex = 0;
            cboKhoi.SelectedIndex = 0;
            LoadData();
            SetControlState(false);
        }

        private void LoadData()
        {
            try
            {
                int? khoi = null;
                if (cboLocKhoi.SelectedIndex > 0)
                    khoi = cboLocKhoi.SelectedIndex + 5;

                DataTable dt = _bll.GetByKhoiVaNamHoc(khoi, null);
                dgvDanhSach.DataSource = dt;

                if (dgvDanhSach.Columns.Contains("MaLop"))
                    dgvDanhSach.Columns["MaLop"].HeaderText = "Mã Lớp";
                if (dgvDanhSach.Columns.Contains("TenLop"))
                    dgvDanhSach.Columns["TenLop"].HeaderText = "Tên Lớp";
                if (dgvDanhSach.Columns.Contains("KhoiLop"))
                    dgvDanhSach.Columns["KhoiLop"].HeaderText = "Khối";
                if (dgvDanhSach.Columns.Contains("NamHoc"))
                    dgvDanhSach.Columns["NamHoc"].HeaderText = "Năm Học";
                if (dgvDanhSach.Columns.Contains("GVCN"))
                    dgvDanhSach.Columns["GVCN"].HeaderText = "Giáo Viên Chủ Nhiệm";
                if (dgvDanhSach.Columns.Contains("SiSo"))
                    dgvDanhSach.Columns["SiSo"].HeaderText = "Sĩ Số";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlState(bool isEditing)
        {
            txtMaLop.Enabled = isEditing && _isAdding;
            txtTenLop.Enabled = isEditing;
            cboKhoi.Enabled = isEditing;
            txtNamHoc.Enabled = isEditing;
            txtGVCN.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnXoa.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLenLop.Enabled = !isEditing && dgvDanhSach.Rows.Count > 0;
            btnLuu.Enabled = isEditing;
            btnHuy.Enabled = isEditing;
            dgvDanhSach.Enabled = !isEditing;
            cboLocKhoi.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            cboKhoi.SelectedIndex = 0;
            txtNamHoc.Text = "2023-2024";
            txtGVCN.Clear();
        }

        private void dgvDanhSach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null && !_isAdding)
            {
                txtMaLop.Text = dgvDanhSach.CurrentRow.Cells["MaLop"].Value?.ToString();
                txtTenLop.Text = dgvDanhSach.CurrentRow.Cells["TenLop"].Value?.ToString();
                cboKhoi.Text = dgvDanhSach.CurrentRow.Cells["KhoiLop"].Value?.ToString();
                txtNamHoc.Text = dgvDanhSach.CurrentRow.Cells["NamHoc"].Value?.ToString();
                txtGVCN.Text = dgvDanhSach.CurrentRow.Cells["GVCN"].Value?.ToString();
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
            txtMaLop.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            _isAdding = false;
            SetControlState(true);
            txtTenLop.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string ma = dgvDanhSach.CurrentRow.Cells["MaLop"].Value.ToString();
            string ten = dgvDanhSach.CurrentRow.Cells["TenLop"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa lớp '{ten}' ({ma}) không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _bll.Delete(ma);
                    MessageBox.Show("Xóa lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                LopHocDTO dto = new LopHocDTO
                {
                    MaLop = txtMaLop.Text.Trim(),
                    TenLop = txtTenLop.Text.Trim(),
                    KhoiLop = Convert.ToInt32(cboKhoi.Text),
                    NamHoc = txtNamHoc.Text.Trim(),
                    GVCN = txtGVCN.Text.Trim()
                };

                if (_isAdding)
                {
                    _bll.Insert(dto);
                    MessageBox.Show("Thêm mới lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _bll.Update(dto);
                    MessageBox.Show("Cập nhật lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnLenLop_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow == null) return;
            string maLopCu = dgvDanhSach.CurrentRow.Cells["MaLop"].Value.ToString();
            string tenLopCu = dgvDanhSach.CurrentRow.Cells["TenLop"].Value.ToString();
            int khoiCu = Convert.ToInt32(dgvDanhSach.CurrentRow.Cells["KhoiLop"].Value);
            string namHocCu = dgvDanhSach.CurrentRow.Cells["NamHoc"].Value.ToString();

            if (khoiCu >= 9)
            {
                MessageBox.Show("Lớp này thuộc khối 9 (đã tốt nghiệp THCS), không thể lên lớp tiếp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int khoiMoi = khoiCu + 1;
            string maLopMoi = maLopCu.Replace(khoiCu.ToString(), khoiMoi.ToString());
            if (maLopMoi == maLopCu) maLopMoi = "L" + khoiMoi + "A";
            string tenLopMoi = tenLopCu.Replace(khoiCu.ToString(), khoiMoi.ToString());

            string namHocMoi = namHocCu;
            string[] parts = namHocCu.Split('-');
            if (parts.Length == 2 && int.TryParse(parts[0], out int y1) && int.TryParse(parts[1], out int y2))
            {
                namHocMoi = $"{y1 + 1}-{y2 + 1}";
            }

            string promptMsg = $"Bạn có muốn thực hiện quy trình lên lớp cho '{tenLopCu}' lên '{tenLopMoi}' (Năm học {namHocMoi}) không?\n\n" +
                               $"- Toàn bộ học sinh của '{tenLopCu}' sẽ được chuyển sang '{tenLopMoi}'.";

            if (MessageBox.Show(promptMsg, "Xác nhận lên lớp (Nghiệp vụ THCS)", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _bll.LenLop(maLopCu, maLopMoi, tenLopMoi, namHocMoi, null);
                    MessageBox.Show($"Lên lớp thành công! Đã chuyển toàn bộ học sinh sang {tenLopMoi}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thực hiện lên lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLopHoc_KeyDown(object sender, KeyEventArgs e)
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
