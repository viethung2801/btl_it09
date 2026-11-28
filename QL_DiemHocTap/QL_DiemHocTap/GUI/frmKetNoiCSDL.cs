using System;
using System.Windows.Forms;
using QL_DiemHocTap.DAL;

namespace QL_DiemHocTap.GUI
{
    public partial class frmKetNoiCSDL : Form
    {
        public frmKetNoiCSDL()
        {
            InitializeComponent();
        }

        private void radWindows_CheckedChanged(object sender, EventArgs e)
        {
            txtUser.Enabled = !radWindows.Checked;
            txtPassword.Enabled = !radWindows.Checked;
        }

        private void radSql_CheckedChanged(object sender, EventArgs e)
        {
            txtUser.Enabled = radSql.Checked;
            txtPassword.Enabled = radSql.Checked;
        }

        private string BuildConnectionString()
        {
            if (radWindows.Checked)
            {
                return $"Server={txtServer.Text.Trim()};Database={txtDatabase.Text.Trim()};Integrated Security=True;TrustServerCertificate=True;";
            }
            else
            {
                return $"Server={txtServer.Text.Trim()};Database={txtDatabase.Text.Trim()};User Id={txtUser.Text.Trim()};Password={txtPassword.Text.Trim()};TrustServerCertificate=True;";
            }
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            string connStr = BuildConnectionString();
            if (DatabaseHelper.TestConnection(connStr))
            {
                MessageBox.Show("Kết nối tới CSDL thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kết nối thất bại! Vui lòng kiểm tra lại thông tin cấu hình.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string connStr = BuildConnectionString();
            if (!DatabaseHelper.TestConnection(connStr))
            {
                if (MessageBox.Show("Không thể kết nối với thông tin trên. Bạn có vẫn muốn lưu không?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
            }

            DatabaseHelper.ConnectionString = connStr;
            MessageBox.Show("Đã lưu cấu hình kết nối CSDL!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
