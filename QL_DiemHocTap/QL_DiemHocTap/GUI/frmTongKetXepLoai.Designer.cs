namespace QL_DiemHocTap.GUI
{
    partial class frmTongKetXepLoai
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
            this.btnLuuXepLoai = new System.Windows.Forms.Button();
            this.btnTinhTongKet = new System.Windows.Forms.Button();
            this.btnTaiDanhSach = new System.Windows.Forms.Button();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboHocKy = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboLopHoc = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTongKet = new System.Windows.Forms.DataGridView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblThongKe = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.groupBoxBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKet)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxBoLoc
            // 
            this.groupBoxBoLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxBoLoc.Controls.Add(this.btnLuuXepLoai);
            this.groupBoxBoLoc.Controls.Add(this.btnTinhTongKet);
            this.groupBoxBoLoc.Controls.Add(this.btnTaiDanhSach);
            this.groupBoxBoLoc.Controls.Add(this.txtNamHoc);
            this.groupBoxBoLoc.Controls.Add(this.label4);
            this.groupBoxBoLoc.Controls.Add(this.cboHocKy);
            this.groupBoxBoLoc.Controls.Add(this.label3);
            this.groupBoxBoLoc.Controls.Add(this.cboLopHoc);
            this.groupBoxBoLoc.Controls.Add(this.label1);
            this.groupBoxBoLoc.Location = new System.Drawing.Point(12, 12);
            this.groupBoxBoLoc.Name = "groupBoxBoLoc";
            this.groupBoxBoLoc.Size = new System.Drawing.Size(960, 70);
            this.groupBoxBoLoc.TabIndex = 0;
            this.groupBoxBoLoc.TabStop = false;
            this.groupBoxBoLoc.Text = "Chọn phạm vi tổng kết";
            // 
            // btnLuuXepLoai
            // 
            this.btnLuuXepLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuXepLoai.Location = new System.Drawing.Point(825, 23);
            this.btnLuuXepLoai.Name = "btnLuuXepLoai";
            this.btnLuuXepLoai.Size = new System.Drawing.Size(120, 28);
            this.btnLuuXepLoai.TabIndex = 8;
            this.btnLuuXepLoai.Text = "&Lưu kết quả (Ctrl+S)";
            this.btnLuuXepLoai.UseVisualStyleBackColor = true;
            this.btnLuuXepLoai.Click += new System.EventHandler(this.btnLuuXepLoai_Click);
            // 
            // btnTinhTongKet
            // 
            this.btnTinhTongKet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTinhTongKet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTinhTongKet.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnTinhTongKet.Location = new System.Drawing.Point(665, 23);
            this.btnTinhTongKet.Name = "btnTinhTongKet";
            this.btnTinhTongKet.Size = new System.Drawing.Size(150, 28);
            this.btnTinhTongKet.TabIndex = 7;
            this.btnTinhTongKet.Text = "⚡ &Tính ĐTB && Xếp loại";
            this.btnTinhTongKet.UseVisualStyleBackColor = true;
            this.btnTinhTongKet.Click += new System.EventHandler(this.btnTinhTongKet_Click);
            // 
            // btnTaiDanhSach
            // 
            this.btnTaiDanhSach.Location = new System.Drawing.Point(540, 25);
            this.btnTaiDanhSach.Name = "btnTaiDanhSach";
            this.btnTaiDanhSach.Size = new System.Drawing.Size(100, 25);
            this.btnTaiDanhSach.TabIndex = 6;
            this.btnTaiDanhSach.Text = "&Tải dữ liệu (F5)";
            this.btnTaiDanhSach.UseVisualStyleBackColor = true;
            this.btnTaiDanhSach.Click += new System.EventHandler(this.btnTaiDanhSach_Click);
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Location = new System.Drawing.Point(420, 27);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(100, 20);
            this.txtNamHoc.TabIndex = 5;
            this.txtNamHoc.Text = "2023-2024";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(362, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Năm học:";
            // 
            // cboHocKy
            // 
            this.cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.FormattingEnabled = true;
            this.cboHocKy.Items.AddRange(new object[] {
            "Học kỳ 1",
            "Học kỳ 2"});
            this.cboHocKy.Location = new System.Drawing.Point(245, 27);
            this.cboHocKy.Name = "cboHocKy";
            this.cboHocKy.Size = new System.Drawing.Size(95, 21);
            this.cboHocKy.TabIndex = 3;
            this.cboHocKy.SelectedIndexChanged += new System.EventHandler(this.cboHocKy_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(195, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Học kỳ:";
            // 
            // cboLopHoc
            // 
            this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLopHoc.FormattingEnabled = true;
            this.cboLopHoc.Location = new System.Drawing.Point(65, 27);
            this.cboLopHoc.Name = "cboLopHoc";
            this.cboLopHoc.Size = new System.Drawing.Size(110, 21);
            this.cboLopHoc.TabIndex = 1;
            this.cboLopHoc.SelectedIndexChanged += new System.EventHandler(this.cboLopHoc_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Lớp học:";
            // 
            // dgvTongKet
            // 
            this.dgvTongKet.AllowUserToAddRows = false;
            this.dgvTongKet.AllowUserToDeleteRows = false;
            this.dgvTongKet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTongKet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTongKet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTongKet.Location = new System.Drawing.Point(12, 88);
            this.dgvTongKet.MultiSelect = false;
            this.dgvTongKet.Name = "dgvTongKet";
            this.dgvTongKet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTongKet.Size = new System.Drawing.Size(960, 420);
            this.dgvTongKet.TabIndex = 1;
            // 
            // panelBottom
            // 
            this.panelBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBottom.Controls.Add(this.lblThongKe);
            this.panelBottom.Controls.Add(this.btnDong);
            this.panelBottom.Location = new System.Drawing.Point(12, 514);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(960, 35);
            this.panelBottom.TabIndex = 2;
            // 
            // lblThongKe
            // 
            this.lblThongKe.AutoSize = true;
            this.lblThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongKe.Location = new System.Drawing.Point(10, 10);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(227, 15);
            this.lblThongKe.TabIndex = 0;
            this.lblThongKe.Text = "Sĩ số: 0 | Giỏi: 0 | Khá: 0 | TB: 0 | Yếu/Kém: 0";
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(870, 4);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(75, 26);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đó&ng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmTongKetXepLoai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.dgvTongKet);
            this.Controls.Add(this.groupBoxBoLoc);
            this.KeyPreview = true;
            this.Name = "frmTongKetXepLoai";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tổng Kết & Xếp Loại Học Kỳ (Học lực + Hạnh kiểm)";
            this.Load += new System.EventHandler(this.frmTongKetXepLoai_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmTongKetXepLoai_KeyDown);
            this.groupBoxBoLoc.ResumeLayout(false);
            this.groupBoxBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKet)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxBoLoc;
        private System.Windows.Forms.ComboBox cboLopHoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnTaiDanhSach;
        private System.Windows.Forms.Button btnTinhTongKet;
        private System.Windows.Forms.Button btnLuuXepLoai;
        private System.Windows.Forms.DataGridView dgvTongKet;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.Button btnDong;
    }
}
