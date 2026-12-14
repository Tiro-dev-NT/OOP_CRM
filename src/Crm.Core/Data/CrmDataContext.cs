using Crm.Core.Models;

namespace Crm.Core.Data
{
    /// <summary>
    /// Gom 4 repository của ứng dụng vào một chỗ.
    /// </summary>
    public class CrmDataContext
    {
        /// <summary>Khách hàng.</summary>
        public IRepository<Customer> Customers { get; } = new InMemoryRepository<Customer>();

        /// <summary>Nhân viên (gồm cả trưởng nhóm).</summary>
        public IRepository<Agent> Agents { get; } = new InMemoryRepository<Agent>();

        /// <summary>Ticket.</summary>
        public IRepository<SupportTicket> Tickets { get; } = new InMemoryRepository<SupportTicket>();

        /// <summary>Tương tác.</summary>
        public IRepository<Interaction> Interactions { get; } = new InMemoryRepository<Interaction>();
    }
}
