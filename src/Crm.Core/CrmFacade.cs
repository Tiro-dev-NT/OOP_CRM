using Crm.Core.Data;
using Crm.Core.Events;
using Crm.Core.Logging;
using Crm.Core.Services;

namespace Crm.Core
{
    /// <summary>
    /// Cửa duy nhất giao diện dùng để làm việc với lõi CRM.
    /// Phần này: field, constructor, lưu file, sự kiện, nhật ký.
    /// </summary>
    // OOP: Facade – giấu 4 service, repository và JSON sau một lớp duy nhất
    public partial class CrmFacade
    {
        private readonly CrmDataContext _data;
        private readonly JsonStorage _storage;
        private readonly string _dataPath;
        private readonly CustomerService _customers;
        private readonly AgentService _agents;
        private readonly TicketService _tickets;
        private readonly ReportService _reports;

        /// <summary>Phát mỗi khi một ticket đổi trạng thái; giao diện đăng ký để hiện thông báo.</summary>
        public event EventHandler<TicketStateChangedEventArgs>? TicketStateChanged;

        /// <summary>
        /// Dựng 4 service, nối AuditLogger vào sự kiện, Attach mọi ticket và dựng lại lịch sử tương tác.
        /// </summary>
        public CrmFacade(CrmDataContext data, JsonStorage storage, string dataPath)
        {
            _data = data;
            _storage = storage;
            _dataPath = dataPath;
            _customers = new CustomerService(data.Customers, data.Tickets);
            _agents = new AgentService(data.Agents, data.Tickets);
            _tickets = new TicketService(data.Tickets, data.Customers, data.Interactions, _agents);
            _reports = new ReportService(data.Tickets, data.Agents, data.Customers, data.Interactions);

            // OOP: Observer – thứ tự R14: ghi log trước, rồi mới báo ra giao diện
            _tickets.TicketStateChanged += AuditLogger.Instance.OnTicketStateChanged;
            _tickets.TicketStateChanged += (sender, e) => TicketStateChanged?.Invoke(this, e);

            foreach (var ticket in data.Tickets.GetAll())
            {
                _tickets.Attach(ticket);
            }
            RebuildHistories();
        }

        /// <summary>Ghi toàn bộ dữ liệu ra file JSON (luật R15).</summary>
        public void Save()
        {
            _storage.Save(_data, _dataPath);
        }

        /// <summary>Nhật ký thay đổi trong phiên chạy này.</summary>
        public IReadOnlyList<string> GetAuditLog()
        {
            return AuditLogger.Instance.Entries;
        }

        /// <summary>Lịch sử không lưu trong JSON của ticket, nên dựng lại từ danh sách tương tác.</summary>
        private void RebuildHistories()
        {
            foreach (var interaction in _data.Interactions.GetAll())
            {
                var ticket = _data.Tickets.Find(t => t.Id == interaction.TicketId).FirstOrDefault();
                ticket?.History.Add(interaction);
            }
        }
    }
}
