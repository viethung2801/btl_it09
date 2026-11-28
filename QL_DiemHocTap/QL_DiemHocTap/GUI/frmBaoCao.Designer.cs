namespace QL_DiemHocTap.GUI
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxPhamVi;
        private System.Windows.Forms.ComboBox cboLoaiBaoCao;
        private System.Windows.Forms.ComboBox cboLopHoc;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.ComboBox cboHocSinh;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label labelLoai;
        private System.Windows.Forms.Label labelLop;
        private System.Windows.Forms.Label labelMon;
        private System.Windows.Forms.Label labelHocSinh;
        private System.Windows.Forms.Label labelHocKy;
        private System.Windows.Forms.Label labelNamHoc;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxPhamVi = new System.Windows.Forms.GroupBox();
            this.cboLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.cboLopHoc = new System.Windows.Forms.ComboBox();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.cboHocSinh = new System.Windows.Forms.ComboBox();
            this.cboHocKy = new System.Windows.Forms.ComboBox();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.labelLoai = new System.Windows.Forms.Label();
            this.labelLop = new System.Windows.Forms.Label();
            this.labelMon = new System.Windows.Forms.Label();
            this.labelHocSinh = new System.Windows.Forms.Label();
            this.labelHocKy = new System.Windows.Forms.Label();
            this.labelNamHoc = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.groupBoxPhamVi.SuspendLayout();
            this.SuspendLayout();
            // groupBoxPhamVi
            this.groupBoxPhamVi.Controls.Add(this.cboLoaiBaoCao);
            this.groupBoxPhamVi.Controls.Add(this.cboLopHoc);
            this.groupBoxPhamVi.Controls.Add(this.cboMonHoc);
            this.groupBoxPhamVi.Controls.Add(this.cboHocSinh);
            this.groupBoxPhamVi.Controls.Add(this.cboHocKy);
            this.groupBoxPhamVi.Controls.Add(this.txtNamHoc);
            this.groupBoxPhamVi.Controls.Add(this.labelLoai);
            this.groupBoxPhamVi.Controls.Add(this.labelLop);
            this.groupBoxPhamVi.Controls.Add(this.labelMon);
            this.groupBoxPhamVi.Controls.Add(this.labelHocSinh);
            this.groupBoxPhamVi.Controls.Add(this.labelHocKy);
            this.groupBoxPhamVi.Controls.Add(this.labelNamHoc);
            this.groupBoxPhamVi.Location = new System.Drawing.Point(12, 12);
            this.groupBoxPhamVi.Name = "groupBoxPhamVi";
            this.groupBoxPhamVi.Size = new System.Drawing.Size(730, 150);
            this.groupBoxPhamVi.TabIndex = 0;
            this.groupBoxPhamVi.TabStop = false;
            this.groupBoxPhamVi.Text = "Chọn loại và phạm vi báo cáo";
            // label/type
            this.labelLoai.AutoSize = true;
            this.labelLoai.Location = new System.Drawing.Point(18, 28);
            this.labelLoai.Text = "Loại báo cáo:";
            this.cboLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiBaoCao.Items.AddRange(new object[] { "Bảng điểm môn học của lớp", "Tổng kết học kỳ của lớp", "Phiếu kết quả học sinh" });
            this.cboLoaiBaoCao.Location = new System.Drawing.Point(105, 25);
            this.cboLoaiBaoCao.Size = new System.Drawing.Size(255, 21);
            this.cboLoaiBaoCao.SelectedIndexChanged += new System.EventHandler(this.cboLoaiBaoCao_SelectedIndexChanged);
            // class
            this.labelLop.AutoSize = true;
            this.labelLop.Location = new System.Drawing.Point(390, 28);
            this.labelLop.Text = "Lớp học:";
            this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopHoc.Location = new System.Drawing.Point(450, 25);
            this.cboLopHoc.Size = new System.Drawing.Size(115, 21);
            this.cboLopHoc.SelectedIndexChanged += new System.EventHandler(this.cboLopHoc_SelectedIndexChanged);
            // semester
            this.labelHocKy.AutoSize = true;
            this.labelHocKy.Location = new System.Drawing.Point(580, 28);
            this.labelHocKy.Text = "Học kỳ:";
            this.cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.Items.AddRange(new object[] { "Học kỳ 1", "Học kỳ 2" });
            this.cboHocKy.Location = new System.Drawing.Point(630, 25);
            this.cboHocKy.Size = new System.Drawing.Size(80, 21);
            // subject
            this.labelMon.AutoSize = true;
            this.labelMon.Location = new System.Drawing.Point(18, 75);
            this.labelMon.Text = "Môn học:";
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.Location = new System.Drawing.Point(105, 72);
            this.cboMonHoc.Size = new System.Drawing.Size(255, 21);
            // student
            this.labelHocSinh.AutoSize = true;
            this.labelHocSinh.Location = new System.Drawing.Point(390, 75);
            this.labelHocSinh.Text = "Học sinh:";
            this.cboHocSinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocSinh.Location = new System.Drawing.Point(450, 72);
            this.cboHocSinh.Size = new System.Drawing.Size(260, 21);
            // year
            this.labelNamHoc.AutoSize = true;
            this.labelNamHoc.Location = new System.Drawing.Point(18, 119);
            this.labelNamHoc.Text = "Năm học:";
            this.txtNamHoc.Location = new System.Drawing.Point(105, 116);
            this.txtNamHoc.ReadOnly = true;
            this.txtNamHoc.Size = new System.Drawing.Size(115, 20);
            // note
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChu.Location = new System.Drawing.Point(18, 178);
            this.lblGhiChu.Text = "Báo cáo được nạp từ stored procedure và hiển thị bằng SAP Crystal Reports Viewer SP40 x64.";
            // buttons
            this.btnXemBaoCao.Location = new System.Drawing.Point(510, 210);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(125, 30);
            this.btnXemBaoCao.Text = "&Xem báo cáo (F5)";
            this.btnXemBaoCao.UseVisualStyleBackColor = true;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            this.btnDong.Location = new System.Drawing.Point(650, 210);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(92, 30);
            this.btnDong.Text = "Đó&ng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 255);
            this.Controls.Add(this.groupBoxPhamVi);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.btnXemBaoCao);
            this.Controls.Add(this.btnDong);
            this.KeyPreview = true;
            this.Name = "frmBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo kết quả học tập";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmBaoCao_KeyDown);
            this.groupBoxPhamVi.ResumeLayout(false);
            this.groupBoxPhamVi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
