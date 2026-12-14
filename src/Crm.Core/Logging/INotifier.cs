namespace Crm.Core.Logging
{
    /// <summary>
    /// Hợp đồng hiển thị thông báo; mỗi giao diện tự cài đặt (console in màu, WinForms ghi thanh trạng thái).
    /// </summary>
    // OOP: Interface – lõi không biết giao diện nào đang hiển thị
    public interface INotifier
    {
        /// <summary>Hiển thị một thông báo.</summary>
        void Notify(string message);
    }
}
