namespace Crm.Core.Enums
{
    /// <summary>
    /// Trạng thái của một ticket hỗ trợ.
    /// </summary>
    public enum TicketState
    {
        /// <summary>Mới tạo, chờ xử lý</summary>
        Open,
        /// <summary>Đang xử lý</summary>
        InProgress,
        /// <summary>Đã giải quyết, chờ đóng</summary>
        Resolved,
        /// <summary>Đã đóng (trạng thái cuối)</summary>
        Closed
    }
}
