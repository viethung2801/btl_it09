namespace QL_DiemHocTap.GUI
{
    partial class frmChuongTrinhHoc
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelBoLoc;
        private System.Windows.Forms.Label lblKhoi;
        private System.Windows.Forms.ComboBox cboKhoi;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Button btnTai;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.Panel panelChucNang;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBoLoc = new System.Windows.Forms.Panel();
            this.lblKhoi = new System.Windows.Forms.Label();
            this.cboKhoi = new System.Windows.Forms.ComboBox();
            this.lblNamHoc = new System.Windows.Forms.Label();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.btnTai = new System.Windows.Forms.Button();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.panelChucNang = new System.Windows.Forms.Panel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.panelBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.panelChucNang.SuspendLayout();
            this.SuspendLayout();
            // panelBoLoc
            this.panelBoLoc.Controls.Add(this.lblKhoi);
            this.panelBoLoc.Controls.Add(this.cboKhoi);
            this.panelBoLoc.Controls.Add(this.lblNamHoc);
            this.panelBoLoc.Controls.Add(this.txtNamHoc);
            this.panelBoLoc.Controls.Add(this.btnTai);
            this.panelBoLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBoLoc.Location = new System.Drawing.Point(0, 0);
            this.panelBoLoc.Name = "panelBoLoc";
            this.panelBoLoc.Size = new System.Drawing.Size(784, 58);
            this.panelBoLoc.TabIndex = 0;
            // lblKhoi
            this.lblKhoi.AutoSize = true;
            this.lblKhoi.Location = new System.Drawing.Point(20, 21);
            this.lblKhoi.Name = "lblKhoi";
            this.lblKhoi.Size = new System.Drawing.Size(31, 13);
            this.lblKhoi.TabIndex = 0;
            this.lblKhoi.Text = "&Khối:";
            // cboKhoi
            this.cboKhoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoi.FormattingEnabled = true;
            this.cboKhoi.Items.AddRange(new object[] { "6", "7", "8", "9" });
            this.cboKhoi.Location = new System.Drawing.Point(60, 17);
            this.cboKhoi.Name = "cboKhoi";
            this.cboKhoi.Size = new System.Drawing.Size(80, 21);
            this.cboKhoi.TabIndex = 1;
            // lblNamHoc
            this.lblNamHoc.AutoSize = true;
            this.lblNamHoc.Location = new System.Drawing.Point(180, 21);
            this.lblNamHoc.Name = "lblNamHoc";
            this.lblNamHoc.Size = new System.Drawing.Size(53, 13);
            this.lblNamHoc.TabIndex = 2;
            this.lblNamHoc.Text = "&Năm học:";
            // txtNamHoc
            this.txtNamHoc.Location = new System.Drawing.Point(240, 18);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(110, 20);
            this.txtNamHoc.TabIndex = 3;
            this.txtNamHoc.Text = "2023-2024";
            // btnTai
            this.btnTai.Location = new System.Drawing.Point(380, 15);
            this.btnTai.Name = "btnTai";
            this.btnTai.Size = new System.Drawing.Size(120, 26);
            this.btnTai.TabIndex = 4;
            this.btnTai.Text = "&Tải danh sách (F5)";
            this.btnTai.UseVisualStyleBackColor = true;
            this.btnTai.Click += new System.EventHandler(this.btnTai_Click);
            // dgvDanhSach
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.AllowUserToDeleteRows = false;
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSach.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvDanhSach.Location = new System.Drawing.Point(0, 58);
            this.dgvDanhSach.MultiSelect = false;
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.RowHeadersVisible = false;
            this.dgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSach.Size = new System.Drawing.Size(784, 421);
            this.dgvDanhSach.TabIndex = 1;
            // panelChucNang
            this.panelChucNang.Controls.Add(this.lblTrangThai);
            this.panelChucNang.Controls.Add(this.btnLuu);
            this.panelChucNang.Controls.Add(this.btnDong);
            this.panelChucNang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelChucNang.Location = new System.Drawing.Point(0, 479);
            this.panelChucNang.Name = "panelChucNang";
            this.panelChucNang.Size = new System.Drawing.Size(784, 62);
            this.panelChucNang.TabIndex = 2;
            // lblTrangThai
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(18, 23);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(150, 13);
            this.lblTrangThai.TabIndex = 0;
            this.lblTrangThai.Text = "Chọn khối và năm học cần cấu hình.";
            // btnLuu
            this.btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLuu.Location = new System.Drawing.Point(570, 17);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 28);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "&Lưu (Ctrl+S)";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // btnDong
            this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDong.Location = new System.Drawing.Point(680, 17);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(85, 28);
            this.btnDong.TabIndex = 2;
            this.btnDong.Text = "Đó&ng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // frmChuongTrinhHoc
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 541);
            this.Controls.Add(this.dgvDanhSach);
            this.Controls.Add(this.panelChucNang);
            this.Controls.Add(this.panelBoLoc);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(700, 450);
            this.Name = "frmChuongTrinhHoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấu hình Chương trình học theo Khối và Năm học";
            this.Load += new System.EventHandler(this.frmChuongTrinhHoc_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmChuongTrinhHoc_KeyDown);
            this.panelBoLoc.ResumeLayout(false);
            this.panelBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.panelChucNang.ResumeLayout(false);
            this.panelChucNang.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
