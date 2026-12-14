using Crm.Core;
using Crm.Core.Logging;
using Crm.WinFormsApp.Views;

namespace Crm.WinFormsApp
{
    /// <summary>
    /// Cửa sổ chính: 4 tab (Khách hàng, Nhân viên, Ticket, Báo cáo) và thanh trạng thái.
    /// </summary>
    public class MainForm : Form
    {
        private readonly CrmFacade _crm;
        private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
        private readonly StatusStrip _statusStrip = new();
        private readonly ToolStripStatusLabel lblStatus = new() { Text = "Sẵn sàng" };
        private readonly List<IRefreshable> _views = new();

        /// <summary>Nhận facade dùng chung từ Program.</summary>
        public MainForm(CrmFacade crm)
        {
            _crm = crm;
            Text = "CRM Nhóm 22 – Quản lý dịch vụ chăm sóc khách hàng";
            Width = 1100;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            AddTab("Khách hàng", new CustomersView(crm));
            AddTab("Nhân viên", new AgentsView(crm));
            AddTab("Ticket", new TicketsView(crm));
            AddTab("Báo cáo", new ReportView(crm));
            _tabs.SelectedIndexChanged += (s, e) => _views[_tabs.SelectedIndex].RefreshData();

            _statusStrip.Items.Add(lblStatus);
            Controls.Add(_tabs);
            Controls.Add(_statusStrip);

            // OOP: Observer + Interface – đăng ký sự kiện của facade, hiển thị qua INotifier
            INotifier notifier = new StatusBarNotifier(lblStatus);
            _crm.TicketStateChanged += (s, e) =>
                notifier.Notify($"Ticket #{e.TicketId} chuyển {e.OldState} → {e.NewState}");
        }

        private void AddTab<TView>(string title, TView view) where TView : UserControl, IRefreshable
        {
            view.Dock = DockStyle.Fill;
            var page = new TabPage(title);
            page.Controls.Add(view);
            _tabs.TabPages.Add(page);
            _views.Add(view);
        }
    }
}
