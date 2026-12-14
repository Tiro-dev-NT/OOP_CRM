using Crm.Core.Data;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.Core.Services
{
    /// <summary>
    /// Báo cáo thống kê, viết hoàn toàn bằng LINQ.
    /// </summary>
    public class ReportService
    {
        private readonly IRepository<SupportTicket> _tickets;
        private readonly IRepository<Agent> _agents;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<Interaction> _interactions;

        /// <summary>Nhận repository qua constructor.</summary>
        public ReportService(IRepository<SupportTicket> tickets, IRepository<Agent> agents,
                             IRepository<Customer> customers, IRepository<Interaction> interactions)
        {
            _tickets = tickets;
            _agents = agents;
            _customers = customers;
            _interactions = interactions;
        }

        /// <summary>Số ticket theo trạng thái, đủ 4 trạng thái kể cả 0.</summary>
        public Dictionary<TicketState, int> CountByState()
        {
            var tickets = _tickets.GetAll();
            return Enum.GetValues<TicketState>()
                .ToDictionary(state => state, state => tickets.Count(t => t.State == state));
        }

        /// <summary>
        /// Khối lượng mỗi nhân viên: số ticket đang mở (Open/InProgress) và số đã giải quyết (Resolved/Closed).
        /// </summary>
        public List<(string AgentName, int OpenCount, int ResolvedCount)> WorkloadByAgent()
        {
            var tickets = _tickets.GetAll();
            return _agents.GetAll()
                .Select(a => (
                    AgentName: a.FullName,
                    OpenCount: tickets.Count(t => t.AssignedAgentId == a.Id
                        && (t.State == TicketState.Open || t.State == TicketState.InProgress)),
                    ResolvedCount: tickets.Count(t => t.AssignedAgentId == a.Id
                        && (t.State == TicketState.Resolved || t.State == TicketState.Closed))))
                .OrderByDescending(x => x.OpenCount)
                .ThenBy(x => x.AgentName)
                .ToList();
        }

        /// <summary>Số giờ trung bình từ lúc tạo đến lúc giải quyết; chưa có ticket giải quyết thì 0.</summary>
        public double AverageResolveHours()
        {
            var hours = _tickets.GetAll()
                .Where(t => t.ResolvedAt != null)
                .Select(t => (t.ResolvedAt!.Value - t.CreatedAt).TotalHours)
                .ToList();
            return hours.Count == 0 ? 0 : hours.Average();
        }

        /// <summary>Những khách có nhiều ticket nhất.</summary>
        public List<(string CustomerName, int TicketCount)> TopCustomers(int count)
        {
            return _tickets.GetAll()
                .GroupBy(t => t.CustomerId)
                .Select(g => (CustomerName: CustomerName(g.Key), TicketCount: g.Count()))
                .OrderByDescending(x => x.TicketCount)
                .ThenBy(x => x.CustomerName)
                .Take(count)
                .ToList();
        }

        /// <summary>Số tương tác theo kênh, đủ 3 kênh kể cả 0.</summary>
        public Dictionary<InteractionChannel, int> CountInteractionsByChannel()
        {
            var interactions = _interactions.GetAll();
            return Enum.GetValues<InteractionChannel>()
                .ToDictionary(channel => channel, channel => interactions.Count(i => i.Channel == channel));
        }

        private string CustomerName(int customerId)
        {
            Customer? customer = _customers.Find(c => c.Id == customerId).FirstOrDefault();
            return customer?.FullName ?? $"Khách #{customerId} (đã xóa)";
        }
    }
}
