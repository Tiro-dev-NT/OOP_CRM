using Crm.Core.Data;
using Crm.Core.Enums;
using Crm.Core.Events;
using Crm.Core.Exceptions;
using Crm.Core.Factories;
using Crm.Core.Models;

namespace Crm.Core.Services
{
    /// <summary>
    /// Nghiệp vụ ticket: tạo, phân công, đổi trạng thái, ghi tương tác, lọc.
    /// </summary>
    public class TicketService
    {
        private readonly IRepository<SupportTicket> _tickets;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<Interaction> _interactions;
        private readonly AgentService _agents;

        /// <summary>Phát lại sự kiện đổi trạng thái của mọi ticket đã Attach.</summary>
        // OOP: Sự kiện – service gom sự kiện của nhiều ticket thành một chỗ để đăng ký
        public event EventHandler<TicketStateChangedEventArgs>? TicketStateChanged;

        /// <summary>Nhận repository và AgentService qua constructor.</summary>
        public TicketService(IRepository<SupportTicket> tickets, IRepository<Customer> customers,
                             IRepository<Interaction> interactions, AgentService agents)
        {
            _tickets = tickets;
            _customers = customers;
            _interactions = interactions;
            _agents = agents;
        }

        /// <summary>Đăng ký nghe sự kiện của một ticket (ticket mới và ticket nạp từ JSON).</summary>
        public void Attach(SupportTicket ticket)
        {
            ticket.StateChanged -= OnTicketStateChanged;   // gỡ trước để không đăng ký 2 lần
            ticket.StateChanged += OnTicketStateChanged;
        }

        /// <summary>Tạo ticket: khách phải tồn tại (R3); khách VIP được nâng lên ít nhất High (R4).</summary>
        public SupportTicket Create(int customerId, string title, string description, TicketPriority priority)
        {
            Customer customer = _customers.GetById(customerId);
            if (customer.Tier == CustomerTier.Vip && priority < TicketPriority.High)
            {
                priority = TicketPriority.High;
            }
            var ticket = new SupportTicket(title, description, customerId, priority);
            _tickets.Add(ticket);
            Attach(ticket);
            return ticket;
        }

        /// <summary>Phân công ticket cho nhân viên (luật R5).</summary>
        public void Assign(int ticketId, int agentId)
        {
            SupportTicket ticket = _tickets.GetById(ticketId);
            if (ticket.AssignedAgentId != null && ticket.AssignedAgentId != agentId)
            {
                // Đổi người phụ trách là "phân công lại", phải đi qua Reassign để kiểm quyền (luật R7)
                throw new ValidationException(
                    $"Ticket #{ticketId} đã có người phụ trách; muốn đổi người thì trưởng nhóm dùng Phân công lại");
            }
            AssignCore(ticket, agentId);
        }

        /// <summary>Tự động giao cho người ít việc nhất (luật R6).</summary>
        public Agent AutoAssign(int ticketId)
        {
            SupportTicket ticket = _tickets.GetById(ticketId);
            EnsureAssignable(ticket);
            if (ticket.AssignedAgentId != null)
            {
                throw new ValidationException($"Ticket #{ticketId} đã có người phụ trách");
            }
            Agent? agent = _agents.GetAvailable().FirstOrDefault();
            if (agent == null)
            {
                throw new AgentOverloadedException("Tất cả nhân viên đều đã đủ việc");
            }
            Assign(ticketId, agent.Id);
            return agent;
        }

        /// <summary>Phân công lại: người thao tác phải là trưởng nhóm (luật R7).</summary>
        public void Reassign(int ticketId, int newAgentId, int byAgentId)
        {
            Agent byAgent = _agents.GetById(byAgentId);
            // OOP: Đa hình – không hỏi "có phải Supervisor không", chỉ hỏi CanReassign
            if (!byAgent.CanReassign || !byAgent.IsActive)
            {
                throw new ValidationException($"{byAgent.FullName} ({byAgent.Role}) không có quyền phân công lại");
            }
            AssignCore(_tickets.GetById(ticketId), newAgentId);
        }

        /// <summary>Bắt đầu xử lý.</summary>
        public void Start(int ticketId)
        {
            _tickets.GetById(ticketId).StartProgress();
        }

        /// <summary>Giải quyết kèm ghi chú.</summary>
        public void Resolve(int ticketId, string note)
        {
            _tickets.GetById(ticketId).Resolve(note);
        }

        /// <summary>Đóng ticket.</summary>
        public void Close(int ticketId)
        {
            _tickets.GetById(ticketId).Close();
        }

        /// <summary>Mở lại ticket đã giải quyết; người phụ trách phải còn nhận được việc (luật R5).</summary>
        public void Reopen(int ticketId)
        {
            SupportTicket ticket = _tickets.GetById(ticketId);
            // Ticket Resolved không tính vào số việc, nên mở lại nghĩa là người phụ trách nhận thêm một việc
            if (ticket.State == TicketState.Resolved && ticket.AssignedAgentId is int agentId)
            {
                EnsureHasCapacity(_agents.GetById(agentId));
            }
            ticket.Reopen();
        }

        /// <summary>Ghi tương tác (luật R11).</summary>
        public Interaction AddInteraction(int ticketId, InteractionChannel channel, int agentId,
                                          string content, string extra)
        {
            SupportTicket ticket = _tickets.GetById(ticketId);
            if (ticket.State == TicketState.Closed)
            {
                throw new ValidationException($"Ticket #{ticketId} đã đóng, không ghi thêm tương tác được");
            }
            _agents.GetById(agentId);   // nhân viên phải tồn tại, không có thì NotFoundException
            // OOP: Factory – không cần biết lớp con nào được tạo
            Interaction interaction = InteractionFactory.Create(channel, ticketId, agentId, content, extra);
            _interactions.Add(interaction);
            ticket.History.Add(interaction);
            return interaction;
        }

        /// <summary>Lọc ticket; tham số null nghĩa là không lọc. Kết quả sắp theo CompareTo (R16).</summary>
        public IEnumerable<SupportTicket> Filter(TicketState? state, TicketPriority? priority,
                                                 int? customerId, int? agentId)
        {
            return _tickets.GetAll()
                .Where(t => state == null || t.State == state)
                .Where(t => priority == null || t.Priority == priority)
                .Where(t => customerId == null || t.CustomerId == customerId)
                .Where(t => agentId == null || t.AssignedAgentId == agentId)
                .OrderBy(t => t)   // dùng IComparable<SupportTicket>
                .ToList();
        }

        /// <summary>Mọi tương tác của mọi ticket của một khách, theo thời gian.</summary>
        public IEnumerable<Interaction> GetCustomerHistory(int customerId)
        {
            _customers.GetById(customerId);
            var ticketIds = _tickets.Find(t => t.CustomerId == customerId).Select(t => t.Id).ToHashSet();
            return _interactions.Find(i => ticketIds.Contains(i.TicketId))
                .OrderBy(i => i.Timestamp)
                .ToList();
        }

        /// <summary>Lấy theo Id.</summary>
        public SupportTicket GetById(int id)
        {
            return _tickets.GetById(id);
        }

        /// <summary>Mọi ticket, sắp theo Id.</summary>
        public IReadOnlyList<SupportTicket> GetAll()
        {
            return _tickets.GetAll();
        }

        /// <summary>Phần chung của Assign và Reassign: kiểm trạng thái ticket và sức chứa của người nhận (R5).</summary>
        private void AssignCore(SupportTicket ticket, int agentId)
        {
            EnsureAssignable(ticket);
            Agent agent = _agents.GetById(agentId);
            EnsureAgentCanTake(agent, ticket);
            ticket.AssignTo(agent.Id);
            _tickets.Update(ticket);
        }

        private void OnTicketStateChanged(object? sender, TicketStateChangedEventArgs e)
        {
            TicketStateChanged?.Invoke(this, e);
        }

        private static void EnsureAssignable(SupportTicket ticket)
        {
            if (ticket.State != TicketState.Open && ticket.State != TicketState.InProgress)
            {
                throw new InvalidStateTransitionException(
                    $"Chỉ phân công được ticket Open hoặc InProgress, ticket #{ticket.Id} đang {ticket.State}");
            }
        }

        private void EnsureAgentCanTake(Agent agent, SupportTicket ticket)
        {
            if (ticket.AssignedAgentId == agent.Id && agent.IsActive)
            {
                return;   // giao lại cho chính người đang giữ: không tăng số việc
            }
            EnsureHasCapacity(agent);
        }

        private void EnsureHasCapacity(Agent agent)
        {
            if (!agent.IsActive)
            {
                throw new ValidationException($"{agent.FullName} đã ngừng hoạt động");
            }
            int openCount = _agents.CountOpenTickets(agent.Id);
            if (openCount >= agent.MaxOpenTickets)
            {
                throw new AgentOverloadedException(
                    $"{agent.FullName} đã đủ {agent.MaxOpenTickets} ticket đang mở, không nhận thêm được");
            }
        }
    }
}
