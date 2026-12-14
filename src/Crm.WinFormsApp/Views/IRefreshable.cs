namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// View nào nạp lại dữ liệu được khi người dùng chuyển tab.
    /// </summary>
    // OOP: Interface – MainForm gọi RefreshData() mà không cần biết đó là view nào
    public interface IRefreshable
    {
        /// <summary>Nạp lại dữ liệu từ facade.</summary>
        void RefreshData();
    }
}
