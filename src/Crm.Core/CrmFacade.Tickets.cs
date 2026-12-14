using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.Core
{
    /// <summary>
    /// Phần ticket của facade. Hàm nào thay đổi dữ liệu thì gọi Save() ở cuối (luật R15).
    /// </summary>
    public partial class CrmFacade
    {
        /// <summary>Tạo ticket.</summary>
        public SupportTicket CreateTicket(int customerId, string title, string description, TicketPriority priority)
        {
            SupportTicket ticket = _tickets.Create(customerId, title, description, priority);
            Save();
            return ticket;
        }

        /// <summary>Phân công ticket.</summary>
        public void AssignTicket(int ticketId, int agentId)
        {
            _tickets.Assign(ticketId, agentId);
            Save();
        }

        /// <summary>Tự động phân công cho người ít việc nhất.</summary>
        public Agent AutoAssignTicket(int ticketId)
        {
            Agent agent = _tickets.AutoAssign(ticketId);
            Save();
            return agent;
        }

        /// <summary>Phân công lại (chỉ trưởng nhóm).</summary>
        public void ReassignTicket(int ticketId, int newAgentId, int byAgentId)
        {
            _tickets.Reassign(ticketId, newAgentId, byAgentId);
            Save();
        }

        /// <summary>Bắt đầu xử lý.</summary>
        public void StartTicket(int ticketId)
        {
            _tickets.Start(ticketId);
            Save();
        }

        /// <summary>Giải quyết kèm ghi chú.</summary>
        public void ResolveTicket(int ticketId, string note)
        {
            _tickets.Resolve(ticketId, note);
            Save();
        }

        /// <summary>Đóng ticket.</summary>
        public void CloseTicket(int ticketId)
        {
            _tickets.Close(ticketId);
            Save();
        }

        /// <summary>Mở lại ticket.</summary>
        public void ReopenTicket(int ticketId)
        {
            _tickets.Reopen(ticketId);
            Save();
        }

        /// <summary>Ghi tương tác.</summary>
        public Interaction AddInteraction(int ticketId, InteractionChannel channel, int agentId, string content, string extra)
        {
            Interaction interaction = _tickets.AddInteraction(ticketId, channel, agentId, content, extra);
            Save();
            return interaction;
        }

        /// <summary>Lọc ticket; bỏ trống tham số nào thì không lọc theo tham số đó.</summary>
        public IEnumerable<SupportTicket> GetTickets(TicketState? state = null, TicketPriority? priority = null,
                                                    int? customerId = null, int? agentId = null)
        {
            return _tickets.Filter(state, priority, customerId, agentId);
        }

        /// <summary>Lấy một ticket.</summary>
        public SupportTicket GetTicket(int ticketId)
        {
            return _tickets.GetById(ticketId);
        }

        /// <summary>Lịch sử tương tác của một khách.</summary>
        public IEnumerable<Interaction> GetCustomerHistory(int customerId)
        {
            return _tickets.GetCustomerHistory(customerId);
        }
    }
}
