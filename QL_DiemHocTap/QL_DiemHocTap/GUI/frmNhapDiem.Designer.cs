namespace QL_DiemHocTap.GUI
{
    partial class frmNhapDiem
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
            this.groupBoxBoLoc = new System.Windows.Forms.GroupBox();
            this.btnTaiDanhSach = new System.Windows.Forms.Button();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboHocKy = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboLopHoc = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvHocSinh = new System.Windows.Forms.DataGridView();
            this.groupBoxNhapDiem = new System.Windows.Forms.GroupBox();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnXoaDiem = new System.Windows.Forms.Button();
            this.btnSuaDiem = new System.Windows.Forms.Button();
            this.btnLuuDiem = new System.Windows.Forms.Button();
            this.dtpNgayKiemTra = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDiemSo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboLoaiDiem = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTenHocSinh = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvDiemChiTiet = new System.Windows.Forms.DataGridView();
            this.groupBoxBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).BeginInit();
            this.groupBoxNhapDiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxBoLoc
            // 
            this.groupBoxBoLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxBoLoc.Controls.Add(this.btnTaiDanhSach);
            this.groupBoxBoLoc.Controls.Add(this.txtNamHoc);
            this.groupBoxBoLoc.Controls.Add(this.label4);
            this.groupBoxBoLoc.Controls.Add(this.cboHocKy);
            this.groupBoxBoLoc.Controls.Add(this.label3);
            this.groupBoxBoLoc.Controls.Add(this.cboMonHoc);
            this.groupBoxBoLoc.Controls.Add(this.label2);
            this.groupBoxBoLoc.Controls.Add(this.cboLopHoc);
            this.groupBoxBoLoc.Controls.Add(this.label1);
            this.groupBoxBoLoc.Location = new System.Drawing.Point(12, 12);
            this.groupBoxBoLoc.Name = "groupBoxBoLoc";
            this.groupBoxBoLoc.Size = new System.Drawing.Size(960, 65);
            this.groupBoxBoLoc.TabIndex = 0;
            this.groupBoxBoLoc.TabStop = false;
            this.groupBoxBoLoc.Text = "Chọn phạm vi vào điểm";
            // 
            // btnTaiDanhSach
            // 
            this.btnTaiDanhSach.Location = new System.Drawing.Point(825, 23);
            this.btnTaiDanhSach.Name = "btnTaiDanhSach";
            this.btnTaiDanhSach.Size = new System.Drawing.Size(120, 26);
            this.btnTaiDanhSach.TabIndex = 8;
            this.btnTaiDanhSach.Text = "&Tải danh sách (F5)";
            this.btnTaiDanhSach.UseVisualStyleBackColor = true;
            this.btnTaiDanhSach.Click += new System.EventHandler(this.btnTaiDanhSach_Click);
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Location = new System.Drawing.Point(695, 26);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(100, 20);
            this.txtNamHoc.TabIndex = 7;
            this.txtNamHoc.Text = "2023-2024";
            this.txtNamHoc.ReadOnly = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(636, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Năm học:";
            // 
            // cboHocKy
            // 
            this.cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.FormattingEnabled = true;
            this.cboHocKy.Items.AddRange(new object[] {
            "Học kỳ 1",
            "Học kỳ 2"});
            this.cboHocKy.Location = new System.Drawing.Point(525, 26);
            this.cboHocKy.Name = "cboHocKy";
            this.cboHocKy.Size = new System.Drawing.Size(90, 21);
            this.cboHocKy.TabIndex = 5;
            this.cboHocKy.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(475, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Học kỳ:";
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(260, 26);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(195, 21);
            this.cboMonHoc.TabIndex = 3;
            this.cboMonHoc.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(202, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Môn học:";
            // 
            // cboLopHoc
            // 
            this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopHoc.FormattingEnabled = true;
            this.cboLopHoc.Location = new System.Drawing.Point(65, 26);
            this.cboLopHoc.Name = "cboLopHoc";
            this.cboLopHoc.Size = new System.Drawing.Size(120, 21);
            this.cboLopHoc.TabIndex = 1;
            this.cboLopHoc.SelectedIndexChanged += new System.EventHandler(this.cboLopHoc_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lớp học:";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(12, 83);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvHocSinh);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxNhapDiem);
            this.splitContainer1.Panel2.Controls.Add(this.dgvDiemChiTiet);
            this.splitContainer1.Size = new System.Drawing.Size(960, 486);
            this.splitContainer1.SplitterDistance = 420;
            this.splitContainer1.TabIndex = 1;
            // 
            // dgvHocSinh
            // 
            this.dgvHocSinh.AllowUserToAddRows = false;
            this.dgvHocSinh.AllowUserToDeleteRows = false;
            this.dgvHocSinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHocSinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHocSinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHocSinh.Location = new System.Drawing.Point(0, 0);
            this.dgvHocSinh.MultiSelect = false;
            this.dgvHocSinh.Name = "dgvHocSinh";
            this.dgvHocSinh.ReadOnly = true;
            this.dgvHocSinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHocSinh.Size = new System.Drawing.Size(420, 486);
            this.dgvHocSinh.TabIndex = 0;
            this.dgvHocSinh.SelectionChanged += new System.EventHandler(this.dgvHocSinh_SelectionChanged);
            // 
            // groupBoxNhapDiem
            // 
            this.groupBoxNhapDiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxNhapDiem.Controls.Add(this.lblDiemTB);
            this.groupBoxNhapDiem.Controls.Add(this.label9);
            this.groupBoxNhapDiem.Controls.Add(this.btnDong);
            this.groupBoxNhapDiem.Controls.Add(this.btnXoaDiem);
            this.groupBoxNhapDiem.Controls.Add(this.btnSuaDiem);
            this.groupBoxNhapDiem.Controls.Add(this.btnLuuDiem);
            this.groupBoxNhapDiem.Controls.Add(this.dtpNgayKiemTra);
            this.groupBoxNhapDiem.Controls.Add(this.label8);
            this.groupBoxNhapDiem.Controls.Add(this.txtDiemSo);
            this.groupBoxNhapDiem.Controls.Add(this.label7);
            this.groupBoxNhapDiem.Controls.Add(this.cboLoaiDiem);
            this.groupBoxNhapDiem.Controls.Add(this.label6);
            this.groupBoxNhapDiem.Controls.Add(this.lblTenHocSinh);
            this.groupBoxNhapDiem.Controls.Add(this.label5);
            this.groupBoxNhapDiem.Location = new System.Drawing.Point(3, 0);
            this.groupBoxNhapDiem.Name = "groupBoxNhapDiem";
            this.groupBoxNhapDiem.Size = new System.Drawing.Size(530, 150);
            this.groupBoxNhapDiem.TabIndex = 0;
            this.groupBoxNhapDiem.TabStop = false;
            this.groupBoxNhapDiem.Text = "Nhập điểm chi tiết";
            // 
            // lblDiemTB
            // 
            this.lblDiemTB.AutoSize = true;
            this.lblDiemTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiemTB.ForeColor = System.Drawing.Color.DarkRed;
            this.lblDiemTB.Location = new System.Drawing.Point(430, 23);
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Size = new System.Drawing.Size(35, 18);
            this.lblDiemTB.TabIndex = 12;
            this.lblDiemTB.Text = "---";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(355, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 15);
            this.label9.TabIndex = 11;
            this.label9.Text = "ĐTB môn:";
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(420, 105);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(85, 28);
            this.btnDong.TabIndex = 10;
            this.btnDong.Text = "Đó&ng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnXoaDiem
            // 
            this.btnXoaDiem.Location = new System.Drawing.Point(280, 105);
            this.btnXoaDiem.Name = "btnXoaDiem";
            this.btnXoaDiem.Size = new System.Drawing.Size(110, 28);
            this.btnXoaDiem.TabIndex = 9;
            this.btnXoaDiem.Text = "&Xóa điểm (Del)";
            this.btnXoaDiem.UseVisualStyleBackColor = true;
            this.btnXoaDiem.Click += new System.EventHandler(this.btnXoaDiem_Click);
            // 
            // btnSuaDiem
            // 
            this.btnSuaDiem.Location = new System.Drawing.Point(150, 105);
            this.btnSuaDiem.Name = "btnSuaDiem";
            this.btnSuaDiem.Size = new System.Drawing.Size(120, 28);
            this.btnSuaDiem.TabIndex = 9;
            this.btnSuaDiem.Text = "&Sửa điểm (Ctrl+E)";
            this.btnSuaDiem.UseVisualStyleBackColor = true;
            this.btnSuaDiem.Click += new System.EventHandler(this.btnSuaDiem_Click);
            // 
            // btnLuuDiem
            // 
            this.btnLuuDiem.Location = new System.Drawing.Point(15, 105);
            this.btnLuuDiem.Name = "btnLuuDiem";
            this.btnLuuDiem.Size = new System.Drawing.Size(125, 28);
            this.btnLuuDiem.TabIndex = 8;
            this.btnLuuDiem.Text = "&Lưu điểm (Ctrl+S)";
            this.btnLuuDiem.UseVisualStyleBackColor = true;
            this.btnLuuDiem.Click += new System.EventHandler(this.btnLuuDiem_Click);
            // 
            // dtpNgayKiemTra
            // 
            this.dtpNgayKiemTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayKiemTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayKiemTra.Location = new System.Drawing.Point(368, 65);
            this.dtpNgayKiemTra.Name = "dtpNgayKiemTra";
            this.dtpNgayKiemTra.Size = new System.Drawing.Size(100, 20);
            this.dtpNgayKiemTra.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(308, 68);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Ngày KT:";
            // 
            // txtDiemSo
            // 
            this.txtDiemSo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiemSo.ForeColor = System.Drawing.Color.Blue;
            this.txtDiemSo.Location = new System.Drawing.Point(232, 65);
            this.txtDiemSo.Name = "txtDiemSo";
            this.txtDiemSo.Size = new System.Drawing.Size(60, 22);
            this.txtDiemSo.TabIndex = 5;
            this.txtDiemSo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiemSo_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(202, 68);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "Điểm:";
            // 
            // cboLoaiDiem
            // 
            this.cboLoaiDiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDiem.FormattingEnabled = true;
            this.cboLoaiDiem.Location = new System.Drawing.Point(75, 65);
            this.cboLoaiDiem.Name = "cboLoaiDiem";
            this.cboLoaiDiem.Size = new System.Drawing.Size(115, 21);
            this.cboLoaiDiem.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Loại điểm:";
            // 
            // lblTenHocSinh
            // 
            this.lblTenHocSinh.AutoSize = true;
            this.lblTenHocSinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenHocSinh.ForeColor = System.Drawing.Color.Navy;
            this.lblTenHocSinh.Location = new System.Drawing.Point(82, 25);
            this.lblTenHocSinh.Name = "lblTenHocSinh";
            this.lblTenHocSinh.Size = new System.Drawing.Size(116, 15);
            this.lblTenHocSinh.TabIndex = 1;
            this.lblTenHocSinh.Text = "(Chưa chọn HS)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Học sinh:";
            // 
            // dgvDiemChiTiet
            // 
            this.dgvDiemChiTiet.AllowUserToAddRows = false;
            this.dgvDiemChiTiet.AllowUserToDeleteRows = false;
            this.dgvDiemChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiemChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiemChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiemChiTiet.Location = new System.Drawing.Point(3, 156);
            this.dgvDiemChiTiet.MultiSelect = false;
            this.dgvDiemChiTiet.Name = "dgvDiemChiTiet";
            this.dgvDiemChiTiet.ReadOnly = true;
            this.dgvDiemChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiemChiTiet.Size = new System.Drawing.Size(530, 330);
            this.dgvDiemChiTiet.TabIndex = 1;
            // 
            // frmNhapDiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 581);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.groupBoxBoLoc);
            this.KeyPreview = true;
            this.Name = "frmNhapDiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhập Điểm Môn Học Cho Học Sinh";
            this.Load += new System.EventHandler(this.frmNhapDiem_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmNhapDiem_KeyDown);
            this.groupBoxBoLoc.ResumeLayout(false);
            this.groupBoxBoLoc.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).EndInit();
            this.groupBoxNhapDiem.ResumeLayout(false);
            this.groupBoxNhapDiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiemChiTiet)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxBoLoc;
        private System.Windows.Forms.Button btnTaiDanhSach;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboLopHoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvHocSinh;
        private System.Windows.Forms.GroupBox groupBoxNhapDiem;
        private System.Windows.Forms.DataGridView dgvDiemChiTiet;
        private System.Windows.Forms.Label lblTenHocSinh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboLoaiDiem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDiemSo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpNgayKiemTra;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnXoaDiem;
        private System.Windows.Forms.Button btnSuaDiem;
        private System.Windows.Forms.Button btnLuuDiem;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.Label label9;
    }
}
