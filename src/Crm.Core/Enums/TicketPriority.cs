namespace Crm.Core.Enums
{
    /// <summary>
    /// Mức ưu tiên của ticket; số càng lớn càng gấp.
    /// </summary>
    public enum TicketPriority
    {
        /// <summary>Thấp</summary>
        Low = 1,
        /// <summary>Trung bình</summary>
        Medium = 2,
        /// <summary>Cao</summary>
        High = 3,
        /// <summary>Khẩn cấp</summary>
        Urgent = 4
    }
}
