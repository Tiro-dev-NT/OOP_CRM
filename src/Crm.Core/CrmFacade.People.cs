using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.Core
{
    /// <summary>
    /// Phần khách hàng, nhân viên và báo cáo của facade.
    /// </summary>
    public partial class CrmFacade
    {
        /// <summary>Thêm khách hàng.</summary>
        public Customer AddCustomer(string fullName, string email, string phone, CustomerTier tier, string company)
        {
            Customer customer = _customers.Create(fullName, email, phone, tier, company);
            Save();
            return customer;
        }

        /// <summary>Sửa khách hàng.</summary>
        public void UpdateCustomer(int id, string fullName, string email, string phone, CustomerTier tier, string company)
        {
            _customers.Update(id, fullName, email, phone, tier, company);
            Save();
        }

        /// <summary>Xóa khách hàng.</summary>
        public void DeleteCustomer(int id)
        {
            _customers.Delete(id);
            Save();
        }

        /// <summary>Tìm khách hàng.</summary>
        public IEnumerable<Customer> SearchCustomers(string keyword)
        {
            return _customers.Search(keyword);
        }

        /// <summary>Mọi khách hàng.</summary>
        public IReadOnlyList<Customer> GetCustomers()
        {
            return _customers.GetAll();
        }

        /// <summary>Lấy một khách hàng.</summary>
        public Customer GetCustomer(int id)
        {
            return _customers.GetById(id);
        }

        /// <summary>Thêm nhân viên hoặc trưởng nhóm.</summary>
        public Agent AddAgent(string fullName, string email, string phone, string department, bool isSupervisor)
        {
            Agent agent = _agents.Create(fullName, email, phone, department, isSupervisor);
            Save();
            return agent;
        }

        /// <summary>Ngừng hoạt động nhân viên.</summary>
        public void DeactivateAgent(int id)
        {
            _agents.Deactivate(id);
            Save();
        }

        /// <summary>Mọi nhân viên.</summary>
        public IReadOnlyList<Agent> GetAgents()
        {
            return _agents.GetAll();
        }

        /// <summary>Số ticket đang mở của một nhân viên.</summary>
        public int CountOpenTickets(int agentId)
        {
            return _agents.CountOpenTickets(agentId);
        }

        /// <summary>Báo cáo số ticket theo trạng thái.</summary>
        public Dictionary<TicketState, int> ReportByState()
        {
            return _reports.CountByState();
        }

        /// <summary>Báo cáo khối lượng việc theo nhân viên.</summary>
        public List<(string AgentName, int OpenCount, int ResolvedCount)> ReportWorkload()
        {
            return _reports.WorkloadByAgent();
        }

        /// <summary>Báo cáo số giờ xử lý trung bình.</summary>
        public double ReportAverageResolveHours()
        {
            return _reports.AverageResolveHours();
        }

        /// <summary>Báo cáo top khách hàng nhiều ticket nhất.</summary>
        public List<(string CustomerName, int TicketCount)> ReportTopCustomers(int count)
        {
            return _reports.TopCustomers(count);
        }

        /// <summary>Báo cáo số tương tác theo kênh.</summary>
        public Dictionary<InteractionChannel, int> ReportByChannel()
        {
            return _reports.CountInteractionsByChannel();
        }
    }
}
