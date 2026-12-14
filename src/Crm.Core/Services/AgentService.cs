using Crm.Core.Data;
using Crm.Core.Enums;
using Crm.Core.Exceptions;
using Crm.Core.Models;

namespace Crm.Core.Services
{
    /// <summary>
    /// Nghiệp vụ nhân viên: thêm, ngừng hoạt động, đếm việc, tìm người còn rảnh.
    /// </summary>
    public class AgentService
    {
        private readonly IRepository<Agent> _agents;
        private readonly IRepository<SupportTicket> _tickets;

        /// <summary>Nhận repository qua constructor.</summary>
        public AgentService(IRepository<Agent> agents, IRepository<SupportTicket> tickets)
        {
            _agents = agents;
            _tickets = tickets;
        }

        /// <summary>Thêm nhân viên hoặc trưởng nhóm; email không trùng (luật R1).</summary>
        public Agent Create(string fullName, string email, string phone, string department, bool isSupervisor)
        {
            // OOP: Đa hình – biến kiểu Agent có thể giữ đối tượng Supervisor
            Agent agent = isSupervisor
                ? new Supervisor(fullName, email, phone, department)
                : new Agent(fullName, email, phone, department);

            bool taken = _agents.Find(a => string.Equals(a.Email, agent.Email, StringComparison.OrdinalIgnoreCase)).Any();
            if (taken)
            {
                throw new ValidationException($"Email {agent.Email} đã được nhân viên khác sử dụng");
            }
            return _agents.Add(agent);
        }

        /// <summary>Ngừng hoạt động; còn ticket Open/InProgress thì từ chối (luật R13).</summary>
        public void Deactivate(int id)
        {
            Agent agent = _agents.GetById(id);
            int openCount = CountOpenTickets(id);
            if (openCount > 0)
            {
                throw new ValidationException(
                    $"Không thể ngừng hoạt động {agent.FullName}: còn {openCount} ticket đang mở");
            }
            agent.Deactivate();
            _agents.Update(agent);
        }

        /// <summary>Số ticket được giao đang Open hoặc InProgress.</summary>
        public int CountOpenTickets(int agentId)
        {
            return _tickets.Find(t => t.AssignedAgentId == agentId
                && (t.State == TicketState.Open || t.State == TicketState.InProgress)).Count();
        }

        /// <summary>Nhân viên còn hoạt động và chưa đủ việc, người ít việc đứng trước.</summary>
        public IEnumerable<Agent> GetAvailable()
        {
            return _agents.GetAll()
                .Where(a => a.IsActive && CountOpenTickets(a.Id) < a.MaxOpenTickets)
                .OrderBy(a => CountOpenTickets(a.Id))
                .ThenBy(a => a.Id)
                .ToList();
        }

        /// <summary>Lấy theo Id.</summary>
        public Agent GetById(int id)
        {
            return _agents.GetById(id);
        }

        /// <summary>Mọi nhân viên.</summary>
        public IReadOnlyList<Agent> GetAll()
        {
            return _agents.GetAll();
        }
    }
}
