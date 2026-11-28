using System;
using System.Windows.Forms;
using QL_DiemHocTap.DAL;

namespace QL_DiemHocTap.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Tự động kết nối CSDL ngay khi khởi động chương trình
            AutoConnectDatabase();
        }

        public void AutoConnectDatabase()
        {
            bool ok = DatabaseHelper.TestConnection();
            if (ok)
            {
                lblStatus.Text = "Đã tự động kết nối CSDL thành công";
                lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
                lblServer.Text = "Máy chủ: localhost:1433 | CSDL: QL_DiemTHCS | Trạng thái: Sẵn sàng";
            }
            else
            {
                lblStatus.Text = "Chưa thể kết nối CSDL!";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblServer.Text = "Không kết nối được SQL Server (localhost:1433)";

                if (MessageBox.Show("Không thể tự động kết nối tới Cơ sở dữ liệu SQL Server (localhost:1433)!\nBạn có muốn mở hộp thoại cấu hình kết nối không?",
                    "Cảnh báo kết nối CSDL", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    mnuKetNoi_Click(null, null);
                }
            }
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void OpenChildForm<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }
            T frm = new T();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuKetNoi_Click(object sender, EventArgs e)
        {
            frmKetNoiCSDL f = new frmKetNoiCSDL();
            if (f.ShowDialog() == DialogResult.OK)
            {
                AutoConnectDatabase();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi chương trình?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuLopHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmLopHoc>();
        }

        private void mnuHocSinh_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmHocSinh>();
        }

        private void mnuNhomMon_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmNhomMonHoc>();
        }

        private void mnuMonHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmMonHoc>();
        }

        private void mnuChuongTrinhHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmChuongTrinhHoc>();
        }

        private void mnuLoaiDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmLoaiDiem>();
        }

        private void mnuNhapDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmNhapDiem>();
        }

        private void mnuTraCuuDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmTraCuuDiem>();
        }

        private void mnuTongKetXepLoai_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmTongKetXepLoai>();
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmBaoCao>();
        }

        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHoriz_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVert_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "CHƯƠNG TRÌNH QUẢN LÝ ĐIỂM HỌC TẬP HỌC SINH THCS (CẤP 2)\n" +
                "Môn học: Lập trình Hướng sự kiện (IT09.064)\n" +
                "Trường Đại học Mở Hà Nội (HOU)\n" +
                "Phiên bản: 1.0.0\n\n" +
                "Các phím tắt chính:\n" +
                "- Ctrl + L: Mở Quản lý Lớp học\n" +
                "- Ctrl + H: Mở Quản lý Học sinh\n" +
                "- Ctrl + O: Mở Quản lý Môn học\n" +
                "- Ctrl + G: Mở Chương trình học theo năm\n" +
                "- Ctrl + P: Mở Nhập điểm học sinh\n" +
                "- Ctrl + T: Mở Tra cứu điểm\n" +
                "- Ctrl + X: Mở Tổng kết & Xếp loại\n" +
                "- Ctrl + B: Mở Báo cáo kết quả học tập\n" +
                "- Trong các form dữ liệu:\n" +
                "   + Ctrl + N: Thêm mới | Ctrl + S: Lưu dữ liệu\n" +
                "   + Ctrl + E: Sửa | Delete: Xóa | Esc: Hủy bỏ | F5: Nạp lại",
                "Thông tin chương trình",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
