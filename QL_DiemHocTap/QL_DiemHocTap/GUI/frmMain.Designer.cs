namespace QL_DiemHocTap.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKetNoi = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLopHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHocSinh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNhomMon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMonHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChuongTrinhHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLoaiDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhapDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuuDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTongKet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTongKetXepLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCuaSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileHoriz = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileVert = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDongTatCa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongTin = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblServer = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuDiem,
            this.mnuTongKet,
            this.mnuCuaSo,
            this.mnuTroGiup});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKetNoi,
            this.toolStripSeparator1,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(72, 20);
            this.mnuHeThong.Text = "&Hệ Thống";
            // 
            // mnuKetNoi
            // 
            this.mnuKetNoi.Name = "mnuKetNoi";
            this.mnuKetNoi.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K)));
            this.mnuKetNoi.Size = new System.Drawing.Size(233, 22);
            this.mnuKetNoi.Text = "&Cấu hình kết nối CSDL";
            this.mnuKetNoi.Click += new System.EventHandler(this.mnuKetNoi_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(230, 6);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuThoat.Size = new System.Drawing.Size(233, 22);
            this.mnuThoat.Text = "Th&oát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLopHoc,
            this.mnuHocSinh,
            this.toolStripSeparator2,
            this.mnuNhomMon,
            this.mnuMonHoc,
            this.mnuChuongTrinhHoc,
            this.mnuLoaiDiem});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(74, 20);
            this.mnuDanhMuc.Text = "&Danh Mục";
            // 
            // mnuLopHoc
            // 
            this.mnuLopHoc.Name = "mnuLopHoc";
            this.mnuLopHoc.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.mnuLopHoc.Size = new System.Drawing.Size(226, 22);
            this.mnuLopHoc.Text = "Quản lý &Lớp học";
            this.mnuLopHoc.Click += new System.EventHandler(this.mnuLopHoc_Click);
            // 
            // mnuHocSinh
            // 
            this.mnuHocSinh.Name = "mnuHocSinh";
            this.mnuHocSinh.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H)));
            this.mnuHocSinh.Size = new System.Drawing.Size(226, 22);
            this.mnuHocSinh.Text = "Quản lý &Học sinh";
            this.mnuHocSinh.Click += new System.EventHandler(this.mnuHocSinh_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(223, 6);
            // 
            // mnuNhomMon
            // 
            this.mnuNhomMon.Name = "mnuNhomMon";
            this.mnuNhomMon.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
            this.mnuNhomMon.Size = new System.Drawing.Size(226, 22);
            this.mnuNhomMon.Text = "Nhóm môn học";
            this.mnuNhomMon.Click += new System.EventHandler(this.mnuNhomMon_Click);
            // 
            // mnuMonHoc
            // 
            this.mnuMonHoc.Name = "mnuMonHoc";
            this.mnuMonHoc.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mnuMonHoc.Size = new System.Drawing.Size(226, 22);
            this.mnuMonHoc.Text = "Danh mục &Môn học";
            this.mnuMonHoc.Click += new System.EventHandler(this.mnuMonHoc_Click);
            // 
            // mnuChuongTrinhHoc
            // 
            this.mnuChuongTrinhHoc.Name = "mnuChuongTrinhHoc";
            this.mnuChuongTrinhHoc.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.mnuChuongTrinhHoc.Size = new System.Drawing.Size(226, 22);
            this.mnuChuongTrinhHoc.Text = "&Chương trình học theo năm";
            this.mnuChuongTrinhHoc.Click += new System.EventHandler(this.mnuChuongTrinhHoc_Click);
            // 
            // mnuLoaiDiem
            // 
            this.mnuLoaiDiem.Name = "mnuLoaiDiem";
            this.mnuLoaiDiem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.mnuLoaiDiem.Size = new System.Drawing.Size(226, 22);
            this.mnuLoaiDiem.Text = "Danh mục &Loại điểm";
            this.mnuLoaiDiem.Click += new System.EventHandler(this.mnuLoaiDiem_Click);
            // 
            // mnuDiem
            // 
            this.mnuDiem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhapDiem,
            this.mnuTraCuuDiem});
            this.mnuDiem.Name = "mnuDiem";
            this.mnuDiem.Size = new System.Drawing.Size(93, 20);
            this.mnuDiem.Text = "&Quản Lý Điểm";
            // 
            // mnuNhapDiem
            // 
            this.mnuNhapDiem.Name = "mnuNhapDiem";
            this.mnuNhapDiem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.mnuNhapDiem.Size = new System.Drawing.Size(225, 22);
            this.mnuNhapDiem.Text = "&Nhập điểm môn học";
            this.mnuNhapDiem.Click += new System.EventHandler(this.mnuNhapDiem_Click);
            // 
            // mnuTraCuuDiem
            // 
            this.mnuTraCuuDiem.Name = "mnuTraCuuDiem";
            this.mnuTraCuuDiem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.mnuTraCuuDiem.Size = new System.Drawing.Size(225, 22);
            this.mnuTraCuuDiem.Text = "&Tra cứu bảng điểm";
            this.mnuTraCuuDiem.Click += new System.EventHandler(this.mnuTraCuuDiem_Click);
            // 
            // mnuTongKet
            // 
            this.mnuTongKet.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTongKetXepLoai,
            this.mnuBaoCao});
            this.mnuTongKet.Name = "mnuTongKet";
            this.mnuTongKet.Size = new System.Drawing.Size(67, 20);
            this.mnuTongKet.Text = "&Tổng Kết";
            // 
            // mnuTongKetXepLoai
            // 
            this.mnuTongKetXepLoai.Name = "mnuTongKetXepLoai";
            this.mnuTongKetXepLoai.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.mnuTongKetXepLoai.Size = new System.Drawing.Size(225, 22);
            this.mnuTongKetXepLoai.Text = "&Tổng kết & Xếp loại kỳ";
            this.mnuTongKetXepLoai.Click += new System.EventHandler(this.mnuTongKetXepLoai_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuBaoCao.Size = new System.Drawing.Size(225, 22);
            this.mnuBaoCao.Text = "&Báo cáo kết quả học tập";
            this.mnuBaoCao.Click += new System.EventHandler(this.mnuBaoCao_Click);
            // 
            // mnuCuaSo
            // 
            this.mnuCuaSo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCascade,
            this.mnuTileHoriz,
            this.mnuTileVert,
            this.mnuDongTatCa});
            this.mnuCuaSo.Name = "mnuCuaSo";
            this.mnuCuaSo.Size = new System.Drawing.Size(56, 20);
            this.mnuCuaSo.Text = "&Cửa Sổ";
            // 
            // mnuCascade
            // 
            this.mnuCascade.Name = "mnuCascade";
            this.mnuCascade.Size = new System.Drawing.Size(172, 22);
            this.mnuCascade.Text = "Sắp xếp theo tầng";
            this.mnuCascade.Click += new System.EventHandler(this.mnuCascade_Click);
            // 
            // mnuTileHoriz
            // 
            this.mnuTileHoriz.Name = "mnuTileHoriz";
            this.mnuTileHoriz.Size = new System.Drawing.Size(172, 22);
            this.mnuTileHoriz.Text = "Sắp xếp theo hàng";
            this.mnuTileHoriz.Click += new System.EventHandler(this.mnuTileHoriz_Click);
            // 
            // mnuTileVert
            // 
            this.mnuTileVert.Name = "mnuTileVert";
            this.mnuTileVert.Size = new System.Drawing.Size(172, 22);
            this.mnuTileVert.Text = "Sắp xếp theo cột";
            this.mnuTileVert.Click += new System.EventHandler(this.mnuTileVert_Click);
            // 
            // mnuDongTatCa
            // 
            this.mnuDongTatCa.Name = "mnuDongTatCa";
            this.mnuDongTatCa.Size = new System.Drawing.Size(172, 22);
            this.mnuDongTatCa.Text = "Đóng tất cả cửa sổ";
            this.mnuDongTatCa.Click += new System.EventHandler(this.mnuDongTatCa_Click);
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThongTin});
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Size = new System.Drawing.Size(64, 20);
            this.mnuTroGiup.Text = "Trợ &Giúp";
            // 
            // mnuThongTin
            // 
            this.mnuThongTin.Name = "mnuThongTin";
            this.mnuThongTin.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuThongTin.Size = new System.Drawing.Size(217, 22);
            this.mnuThongTin.Text = "&Thông tin chương trình";
            this.mnuThongTin.Click += new System.EventHandler(this.mnuThongTin_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblServer,
            this.lblTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 705);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1008, 24);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(122, 19);
            this.lblStatus.Text = "Hệ thống đã sẵn sàng";
            // 
            // lblServer
            // 
            this.lblServer.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)));
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(761, 19);
            this.lblServer.Spring = true;
            this.lblServer.Text = "Máy chủ: localhost:1433 | CSDL: QL_DiemTHCS";
            // 
            // lblTime
            // 
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(110, 19);
            this.lblTime.Text = "16/09/2026 13:30:00";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chương trình Quản lý Điểm học tập THCS - Đề 02";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuKetNoi;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuLopHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuHocSinh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuNhomMon;
        private System.Windows.Forms.ToolStripMenuItem mnuMonHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuChuongTrinhHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuLoaiDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuNhapDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuuDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuTongKet;
        private System.Windows.Forms.ToolStripMenuItem mnuTongKetXepLoai;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTileHoriz;
        private System.Windows.Forms.ToolStripMenuItem mnuTileVert;
        private System.Windows.Forms.ToolStripMenuItem mnuDongTatCa;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuThongTin;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblServer;
        private System.Windows.Forms.ToolStripStatusLabel lblTime;
        private System.Windows.Forms.Timer timerClock;
    }
}
