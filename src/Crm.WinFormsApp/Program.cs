using Crm.Core;
using Crm.Core.Exceptions;

namespace Crm.WinFormsApp
{
    internal static class Program
    {
        /// <summary>Điểm vào của ứng dụng WinForms.</summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            CrmFacade crm;
            try
            {
                crm = CrmBootstrap.Create(FindDataPath());
            }
            catch (CrmException ex)
            {
                MessageBox.Show(ex.Message + "\n\nHãy sửa hoặc xóa file dữ liệu rồi mở lại.",
                    "Không nạp được dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new MainForm(crm));
        }

        /// <summary>
        /// Tìm thư mục gốc repo (có CrmApp.sln) để dùng chung file dữ liệu với bản console.
        /// Không tìm thấy thì dùng đường dẫn mặc định cạnh file chạy.
        /// </summary>
        private static string FindDataPath()
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder != null)
            {
                if (File.Exists(Path.Combine(folder.FullName, "CrmApp.sln")))
                {
                    return Path.Combine(folder.FullName, CrmBootstrap.DefaultDataPath);
                }
                folder = folder.Parent;
            }
            return CrmBootstrap.DefaultDataPath;
        }
    }
}
