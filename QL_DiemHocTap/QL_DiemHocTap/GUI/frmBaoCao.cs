using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;

namespace QL_DiemHocTap.GUI
{
    public partial class frmBaoCao : Form
    {
        private readonly BaoCaoBLL _baoCaoBll = new BaoCaoBLL();
        private readonly LopHocBLL _lopBll = new LopHocBLL();
        private readonly HocSinhBLL _hocSinhBll = new HocSinhBLL();
        private readonly MonHocBLL _monHocBll = new MonHocBLL();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            cboLoaiBaoCao.SelectedIndex = 0;
            cboHocKy.SelectedIndex = 0;

            DataTable lop = _lopBll.GetAll();
            cboLopHoc.DataSource = lop;
            cboLopHoc.DisplayMember = "TenLop";
            cboLopHoc.ValueMember = "MaLop";
            LoadPhamViTheoLop();
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPhamViTheoLop();
        }

        private void LoadPhamViTheoLop()
        {
            if (!(cboLopHoc.SelectedItem is DataRowView row)) return;

            int khoi = Convert.ToInt32(row["KhoiLop"]);
            string namHoc = row["NamHoc"].ToString();
            string maLop = row["MaLop"].ToString();
            txtNamHoc.Text = namHoc;

            DataTable monHoc = _monHocBll.GetByKhoiVaNamHoc(khoi, namHoc);
            cboMonHoc.DataSource = monHoc;
            cboMonHoc.DisplayMember = "TenMonHoc";
            cboMonHoc.ValueMember = "MaMonHoc";

            DataTable hocSinh = _hocSinhBll.GetByLop(maLop);
            cboHocSinh.DataSource = hocSinh;
            cboHocSinh.DisplayMember = "HoTen";
            cboHocSinh.ValueMember = "MaHocSinh";

            btnXemBaoCao.Enabled = cboLoaiBaoCao.SelectedIndex == 1
                || (cboLoaiBaoCao.SelectedIndex == 0 && monHoc.Rows.Count > 0)
                || (cboLoaiBaoCao.SelectedIndex == 2 && hocSinh.Rows.Count > 0);
        }

        private void cboLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool bangDiemMon = cboLoaiBaoCao.SelectedIndex == 0;
            bool phieuCaNhan = cboLoaiBaoCao.SelectedIndex == 2;
            cboMonHoc.Enabled = bangDiemMon;
            cboHocSinh.Enabled = phieuCaNhan;
            LoadPhamViTheoLop();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (cboLopHoc.SelectedValue == null) return;

            try
            {
                int hocKy = cboHocKy.SelectedIndex + 1;
                string namHoc = txtNamHoc.Text.Trim();
                string maLop = cboLopHoc.SelectedValue.ToString();
                DataTable data;
                string template;
                string title;

                switch (cboLoaiBaoCao.SelectedIndex)
                {
                    case 0:
                        if (cboMonHoc.SelectedValue == null)
                            throw new InvalidOperationException("Lớp chưa có môn học trong chương trình năm học này!");
                        data = _baoCaoBll.GetBangDiemMonHoc(maLop, cboMonHoc.SelectedValue.ToString(), hocKy, namHoc);
                        template = "rptBangDiemMonHoc.rpt";
                        title = "Bảng điểm môn học";
                        break;
                    case 1:
                        data = _baoCaoBll.GetTongKetLop(maLop, hocKy, namHoc);
                        template = "rptTongKetLop.rpt";
                        title = "Tổng kết học kỳ của lớp";
                        break;
                    case 2:
                        if (cboHocSinh.SelectedValue == null)
                            throw new InvalidOperationException("Lớp chưa có học sinh để lập phiếu kết quả!");
                        data = _baoCaoBll.GetPhieuKetQuaHocSinh(cboHocSinh.SelectedValue.ToString(), hocKy, namHoc);
                        template = "rptPhieuKetQuaHocSinh.rpt";
                        title = "Phiếu kết quả học sinh";
                        break;
                    default:
                        return;
                }

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu phù hợp để lập báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", template);
                frmXemBaoCao viewer = new frmXemBaoCao(data, reportPath, title);
                viewer.MdiParent = MdiParent;
                viewer.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở báo cáo: " + ex.Message, "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmBaoCao_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                btnXemBaoCao.PerformClick();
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
