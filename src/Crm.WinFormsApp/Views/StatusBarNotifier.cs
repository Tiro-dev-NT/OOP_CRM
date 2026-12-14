using Crm.Core.Logging;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Hiển thị thông báo lên thanh trạng thái dưới đáy cửa sổ.
    /// </summary>
    // OOP: Interface – cùng hợp đồng INotifier với ConsoleNotifier; lõi không cần biết đang ở giao diện nào
    public class StatusBarNotifier : INotifier
    {
        private readonly ToolStripStatusLabel _label;

        /// <summary>Nhận nhãn trạng thái cần cập nhật.</summary>
        public StatusBarNotifier(ToolStripStatusLabel label)
        {
            _label = label;
        }

        /// <summary>Ghi thông báo kèm giờ lên thanh trạng thái.</summary>
        public void Notify(string message)
        {
            _label.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
        }
    }
}
