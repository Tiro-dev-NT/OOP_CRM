using Crm.Core.Logging;

namespace Crm.ConsoleApp
{
    /// <summary>
    /// Hiển thị thông báo trên console bằng chữ vàng.
    /// </summary>
    // OOP: Interface – cùng hợp đồng INotifier với StatusBarNotifier bên WinForms
    public class ConsoleNotifier : INotifier
    {
        /// <summary>In "[Thông báo] ..." màu vàng.</summary>
        public void Notify(string message)
        {
            InputHelper.WriteColor($"[Thông báo] {message}", ConsoleColor.Yellow);
        }
    }
}
