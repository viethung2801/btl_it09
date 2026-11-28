namespace QL_DiemHocTap.GUI
{
    partial class frmXemBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelViewer;
        private System.Windows.Forms.Label lblTrangThai;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelViewer = new System.Windows.Forms.Panel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.panelViewer.SuspendLayout();
            this.SuspendLayout();
            this.panelViewer.Controls.Add(this.lblTrangThai);
            this.panelViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelViewer.Location = new System.Drawing.Point(0, 0);
            this.panelViewer.Name = "panelViewer";
            this.panelViewer.Size = new System.Drawing.Size(984, 661);
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrangThai.Visible = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.panelViewer);
            this.MinimumSize = new System.Drawing.Size(800, 550);
            this.Name = "frmXemBaoCao";
            this.Text = "Xem báo cáo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmXemBaoCao_Load);
            this.panelViewer.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
