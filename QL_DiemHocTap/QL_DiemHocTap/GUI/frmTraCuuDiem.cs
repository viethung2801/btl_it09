using System;
using System.Data;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;

namespace QL_DiemHocTap.GUI
{
    public partial class frmTraCuuDiem : Form
    {
        private readonly LopHocBLL _lopBll = new LopHocBLL();
        private readonly HocSinhBLL _hsBll = new HocSinhBLL();
        private readonly MonHocBLL _monBll = new MonHocBLL();
        private readonly DiemBLL _diemBll = new DiemBLL();

        public frmTraCuuDiem()
        {
            InitializeComponent();
        }

        private void frmTraCuuDiem_Load(object sender, EventArgs e)
        {
            cboHocKy.SelectedIndex = 0;
            LoadLopHoc();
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
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLopHoc.SelectedItem == null || cboLopHoc.SelectedValue == null) return;
            DataRowView row = cboLopHoc.SelectedItem as DataRowView;
            if (row != null)
            {
                int khoi = Convert.ToInt32(row["KhoiLop"]);
                string namHoc = row["NamHoc"].ToString();
                txtNamHoc.Text = namHoc;

                // Nạp học sinh của lớp + Tất cả
                string maLop = row["MaLop"].ToString();
                DataTable dtHS = _hsBll.GetByLop(maLop);
                DataTable dtHSCombo = dtHS.Copy();
                DataRow rAll = dtHSCombo.NewRow();
                rAll["MaHocSinh"] = "";
                rAll["HoTen"] = "-- Tất cả học sinh trong lớp --";
                dtHSCombo.Rows.InsertAt(rAll, 0);

                cboHocSinh.DataSource = dtHSCombo;
                cboHocSinh.DisplayMember = "HoTen";
                cboHocSinh.ValueMember = "MaHocSinh";
                cboHocSinh.SelectedIndex = 0;

                // Nạp môn học
                DataTable dtMon = _monBll.GetByKhoiVaNamHoc(khoi, namHoc);
                DataTable dtMonCombo = dtMon.Copy();
                DataRow rAllMon = dtMonCombo.NewRow();
                rAllMon["MaMonHoc"] = "";
                rAllMon["TenMonHoc"] = "-- Tất cả môn học --";
                dtMonCombo.Rows.InsertAt(rAllMon, 0);

                cboMonHoc.DataSource = dtMonCombo;
                cboMonHoc.DisplayMember = "TenMonHoc";
                cboMonHoc.ValueMember = "MaMonHoc";
                cboMonHoc.SelectedIndex = 0;
            }
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            if (cboLopHoc.SelectedValue == null) return;

            string maLop = cboLopHoc.SelectedValue.ToString();
            string maHS = cboHocSinh.SelectedValue?.ToString();
            string maMon = cboMonHoc.SelectedValue?.ToString();
            int hocKy = cboHocKy.SelectedIndex + 1;
            string namHoc = txtNamHoc.Text.Trim();

            try
            {
                DataTable dt = _diemBll.TraCuu(maLop, maHS, maMon, hocKy, namHoc);
                dgvKetQua.DataSource = dt;

                if (dgvKetQua.Columns.Contains("MaHocSinh"))
                    dgvKetQua.Columns["MaHocSinh"].HeaderText = "Mã HS";
                if (dgvKetQua.Columns.Contains("HoTen"))
                    dgvKetQua.Columns["HoTen"].HeaderText = "Họ và Tên";
                if (dgvKetQua.Columns.Contains("TenLop"))
                    dgvKetQua.Columns["TenLop"].HeaderText = "Lớp";
                if (dgvKetQua.Columns.Contains("TenMonHoc"))
                    dgvKetQua.Columns["TenMonHoc"].HeaderText = "Môn Học";
                if (dgvKetQua.Columns.Contains("TenLoaiDiem"))
                    dgvKetQua.Columns["TenLoaiDiem"].HeaderText = "Loại Điểm";
                if (dgvKetQua.Columns.Contains("HeSo"))
                    dgvKetQua.Columns["HeSo"].HeaderText = "Hệ Số";
                if (dgvKetQua.Columns.Contains("DiemSo"))
                    dgvKetQua.Columns["DiemSo"].HeaderText = "Điểm Số";
                if (dgvKetQua.Columns.Contains("HocKy"))
                    dgvKetQua.Columns["HocKy"].HeaderText = "Học Kỳ";
                if (dgvKetQua.Columns.Contains("NamHoc"))
                    dgvKetQua.Columns["NamHoc"].HeaderText = "Năm Học";
                if (dgvKetQua.Columns.Contains("NgayKiemTra"))
                {
                    dgvKetQua.Columns["NgayKiemTra"].HeaderText = "Ngày Kiểm Tra";
                    dgvKetQua.Columns["NgayKiemTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                lblTongSoBanGhi.Text = $"Tổng số bản ghi điểm tìm thấy: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTraCuuDiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                btnTraCuu.PerformClick();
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
