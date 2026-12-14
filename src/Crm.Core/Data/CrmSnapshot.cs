using Crm.Core.Models;

namespace Crm.Core.Data
{
    /// <summary>
    /// Ảnh chụp toàn bộ dữ liệu, chỉ dùng để ghi/đọc JSON.
    /// </summary>
    public class CrmSnapshot
    {
        /// <summary>Khách hàng.</summary>
        public List<Customer> Customers { get; set; } = new();

        /// <summary>Nhân viên.</summary>
        public List<Agent> Agents { get; set; } = new();

        /// <summary>Ticket.</summary>
        public List<SupportTicket> Tickets { get; set; } = new();

        /// <summary>Tương tác.</summary>
        public List<Interaction> Interactions { get; set; } = new();
    }
}
