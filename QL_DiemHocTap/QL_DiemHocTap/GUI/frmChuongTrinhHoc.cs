using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;
using QL_DiemHocTap.DTO;

namespace QL_DiemHocTap.GUI
{
    public partial class frmChuongTrinhHoc : Form
    {
        private readonly ChuongTrinhHocBLL _bll = new ChuongTrinhHocBLL();

        public frmChuongTrinhHoc()
        {
            InitializeComponent();
        }

        private void frmChuongTrinhHoc_Load(object sender, EventArgs e)
        {
            cboKhoi.SelectedIndex = 0;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int khoi = Convert.ToInt32(cboKhoi.Text);
                string namHoc = txtNamHoc.Text.Trim();
                dgvDanhSach.DataSource = _bll.GetDanhSach(khoi, namHoc);

                dgvDanhSach.Columns["ApDung"].HeaderText = "Áp dụng";
                dgvDanhSach.Columns["ApDung"].DisplayIndex = 0;
                dgvDanhSach.Columns["MaMonHoc"].HeaderText = "Mã môn";
                dgvDanhSach.Columns["TenMonHoc"].HeaderText = "Tên môn học";
                dgvDanhSach.Columns["TenNhomMon"].HeaderText = "Nhóm môn";
                dgvDanhSach.Columns["MaNhomMon"].Visible = false;
                lblTrangThai.Text = $"Đang cấu hình chương trình khối {khoi}, năm học {namHoc}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chương trình học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!(dgvDanhSach.DataSource is DataTable table)) return;

            try
            {
                Validate();
                dgvDanhSach.EndEdit();
                int khoi = Convert.ToInt32(cboKhoi.Text);
                string namHoc = txtNamHoc.Text.Trim();
                var items = new List<ChuongTrinhHocDTO>();

                foreach (DataRow row in table.Rows)
                {
                    items.Add(new ChuongTrinhHocDTO
                    {
                        MaMonHoc = row["MaMonHoc"].ToString(),
                        TenMonHoc = row["TenMonHoc"].ToString(),
                        KhoiLop = khoi,
                        NamHoc = namHoc,
                        ApDung = row["ApDung"] != DBNull.Value && Convert.ToBoolean(row["ApDung"])
                    });
                }

                _bll.SaveDanhSach(items);
                MessageBox.Show("Đã lưu chương trình học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu chương trình học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmChuongTrinhHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnLuu.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                btnTai.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
                e.Handled = true;
            }
        }
    }
}
