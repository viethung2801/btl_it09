using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using QL_DiemHocTap.BLL;

namespace QL_DiemHocTap.GUI
{
    public partial class frmXemBaoCao : Form
    {
        private readonly DataTable _data;
        private readonly string _reportPath;
        private object _reportDocument;

        public frmXemBaoCao(DataTable data, string reportPath, string title)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _reportPath = reportPath ?? throw new ArgumentNullException(nameof(reportPath));
            InitializeComponent();
            Text = title;
        }

        private void frmXemBaoCao_Load(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_reportPath))
                    throw new FileNotFoundException("Chưa có mẫu Crystal Report: " + Path.GetFileName(_reportPath), _reportPath);

                Type viewerType = ResolveCrystalType(
                    "CrystalDecisions.Windows.Forms.CrystalReportViewer", "CrystalDecisions.Windows.Forms");
                Type reportType = ResolveCrystalType(
                    "CrystalDecisions.CrystalReports.Engine.ReportDocument", "CrystalDecisions.CrystalReports.Engine");
                if (viewerType == null || reportType == null)
                    throw new InvalidOperationException("Chưa cài SAP Crystal Reports runtime SP40 x64.");

                Control viewer = (Control)Activator.CreateInstance(viewerType);
                viewer.Dock = DockStyle.Fill;
                panelViewer.Controls.Add(viewer);

                _reportDocument = Activator.CreateInstance(reportType);
                reportType.GetMethod("Load", new[] { typeof(string) }).Invoke(_reportDocument, new object[] { _reportPath });

                BaoCaoTextContent content = BaoCaoTextFormatter.Format(_data);
                SetTextObject(reportType, "ReportContextObject", content.Context);
                SetTextObject(reportType, "ReportBodyObject", content.Body);
                SetTextObject(reportType, "GeneratedAtObject", "Lập lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

                viewerType.GetProperty("ReportSource").SetValue(viewer, _reportDocument, null);
                MethodInfo refresh = viewerType.GetMethod("RefreshReport", Type.EmptyTypes);
                refresh?.Invoke(viewer, null);
            }
            catch (Exception ex)
            {
                string message = ex is TargetInvocationException && ex.InnerException != null
                    ? ex.InnerException.Message
                    : ex.Message;
                lblTrangThai.Text = message;
                lblTrangThai.Visible = true;
            }
        }

        private static Type ResolveCrystalType(string typeName, string assemblyName)
        {
            Type type = Type.GetType(typeName + ", " + assemblyName, false);
            if (type != null) return type;

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (string.Equals(assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase))
                    return assembly.GetType(typeName, false);
            }

            try
            {
                Assembly assembly = LoadCrystalAssembly(assemblyName);
                return assembly?.GetType(typeName, false);
            }
            catch
            {
                return null;
            }
        }

        private static Assembly LoadCrystalAssembly(string assemblyName)
        {
            string gacRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                "Microsoft.NET", "assembly");
            if (!Directory.Exists(gacRoot)) return null;

            foreach (string gacDirectory in new[] { "GAC_MSIL", "GAC_64", "GAC_32" })
            {
                string assemblyDirectory = Path.Combine(gacRoot, gacDirectory, assemblyName);
                if (!Directory.Exists(assemblyDirectory)) continue;

                foreach (string versionDirectory in Directory.GetDirectories(assemblyDirectory))
                {
                    string assemblyPath = Path.Combine(versionDirectory, assemblyName + ".dll");
                    if (File.Exists(assemblyPath)) return Assembly.LoadFrom(assemblyPath);
                }
            }

            return null;
        }

        private void SetTextObject(Type reportType, string objectName, string value)
        {
            object reportDefinition = reportType.GetProperty("ReportDefinition")?.GetValue(_reportDocument, null);
            object sectionsObject = reportDefinition?.GetType().GetProperty("Sections")?.GetValue(reportDefinition, null);
            if (!(sectionsObject is IEnumerable sections))
                throw new MissingMemberException("Không đọc được danh sách section của mẫu Crystal Report.");

            foreach (object section in sections)
            {
                object reportObjectsObject = section.GetType().GetProperty("ReportObjects")?.GetValue(section, null);
                if (!(reportObjectsObject is IEnumerable reportObjects)) continue;
                foreach (object reportObject in reportObjects)
                {
                    PropertyInfo nameProperty = reportObject.GetType().GetProperty("Name");
                    if (!string.Equals(Convert.ToString(nameProperty?.GetValue(reportObject, null)), objectName, StringComparison.Ordinal))
                        continue;

                    PropertyInfo textProperty = reportObject.GetType().GetProperty("Text");
                    if (textProperty == null || !textProperty.CanWrite)
                        throw new MissingMemberException("Đối tượng " + objectName + " không hỗ trợ nội dung văn bản.");
                    textProperty.SetValue(reportObject, value ?? string.Empty, null);
                    return;
                }
            }

            throw new MissingMemberException("Mẫu Crystal Report thiếu đối tượng " + objectName + ".");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_reportDocument != null)
            {
                _reportDocument.GetType().GetMethod("Close", Type.EmptyTypes)?.Invoke(_reportDocument, null);
                if (_reportDocument is IDisposable disposable) disposable.Dispose();
            }
            base.OnFormClosed(e);
        }
    }
}
