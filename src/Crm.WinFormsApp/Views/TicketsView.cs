using Crm.Core;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Tab ticket: lọc theo trạng thái/ưu tiên, danh sách, tạo, tự động phân công, mở chi tiết.
    /// </summary>
    public class TicketsView : UserControl, IRefreshable
    {
        private const string AllItems = "(Tất cả)";

        private readonly CrmFacade _crm;
        private readonly ComboBox cboState;
        private readonly ComboBox cboPriority;
        private readonly DataGridView dgvTickets = UiHelper.CreateGrid("dgvTickets");

        /// <summary>Nhận facade qua constructor.</summary>
        public TicketsView(CrmFacade crm)
        {
            _crm = crm;
            cboState = FilterCombo<TicketState>("cboState");
            cboPriority = FilterCombo<TicketPriority>("cboPriority");
            Controls.Add(dgvTickets);
            Controls.Add(UiHelper.CreateToolbar(
                new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(3, 8, 0, 0) }, cboState,
                new Label { Text = "Ưu tiên:", AutoSize = true, Margin = new Padding(3, 8, 0, 0) }, cboPriority,
                UiHelper.CreateButton("btnCreate", "Tạo ticket", btnCreate_Click),
                UiHelper.CreateButton("btnAutoAssign", "Tự động phân công", btnAutoAssign_Click),
                UiHelper.CreateButton("btnDetail", "Mở chi tiết", btnDetail_Click)));
            dgvTickets.CellDoubleClick += (s, e) => btnDetail_Click(s, e);
            RefreshData();
        }

        /// <summary>Nạp lại lưới theo bộ lọc; thứ tự theo CompareTo (R16).</summary>
        public void RefreshData()
        {
            var rows = _crm.GetTickets(Selected<TicketState>(cboState), Selected<TicketPriority>(cboPriority))
                .Select(t => new { t.Id, t.Priority, t.State, t.Title, Customer = CustomerName(t.CustomerId),
                                   Agent = AgentName(t.AssignedAgentId), Created = t.CreatedAt.ToString("dd/MM HH:mm") })
                .ToList();
            UiHelper.Bind(dgvTickets, rows, "Id", "Ưu tiên", "Trạng thái", "Tiêu đề", "Khách", "Phụ trách", "Tạo lúc");
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            var builder = new FormBuilder("Tạo ticket");
            var cboCustomer = builder.Add("Khách hàng", FormBuilder.Combo("cboCustomer", _crm.GetCustomers().Cast<object>().ToArray()));
            var txtTitle = builder.Add("Tiêu đề", new TextBox { Name = "txtTitle" });
            var txtDescription = builder.Add("Mô tả", new TextBox { Name = "txtDescription", Multiline = true, Height = 60 });
            var cboNewPriority = builder.Add("Ưu tiên", FormBuilder.Combo("cboNewPriority",
                Enum.GetValues<TicketPriority>().Cast<object>().ToArray(), TicketPriority.Medium));
            SupportTicket? created = null;
            bool saved = builder.ShowDialog(this, () => UiHelper.Try(() =>
            {
                if (cboCustomer.SelectedItem is not Customer customer)
                {
                    throw new Crm.Core.Exceptions.ValidationException("Hãy chọn khách hàng");
                }
                created = _crm.CreateTicket(customer.Id, txtTitle.Text, txtDescription.Text, (TicketPriority)cboNewPriority.SelectedItem!);
            }));
            if (saved && created != null)
            {
                RefreshData();
                if (created.Priority != (TicketPriority)cboNewPriority.SelectedItem!)
                {
                    MessageBox.Show($"Khách VIP: ưu tiên được nâng lên {created.Priority}.", "Đã tạo ticket #" + created.Id);
                }
            }
        }

        private void btnAutoAssign_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvTickets);
            Agent? agent = null;
            if (id != null && UiHelper.Try(() => agent = _crm.AutoAssignTicket(id.Value)))
            {
                RefreshData();
                MessageBox.Show($"Đã giao ticket #{id} cho {agent!.FullName}.", "Tự động phân công");
            }
        }

        private void btnDetail_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvTickets);
            if (id == null)
            {
                return;
            }
            using (var form = new TicketDetailForm(_crm, id.Value))
            {
                form.ShowDialog(this);
            }
            RefreshData();
        }

        private ComboBox FilterCombo<TEnum>(string name) where TEnum : struct, Enum
        {
            var items = new object[] { AllItems }.Concat(Enum.GetValues<TEnum>().Cast<object>()).ToArray();
            ComboBox combo = FormBuilder.Combo(name, items, AllItems);
            combo.Width = 110;
            combo.SelectedIndexChanged += (s, e) => RefreshData();
            return combo;
        }

        private static TEnum? Selected<TEnum>(ComboBox combo) where TEnum : struct, Enum
        {
            return combo.SelectedItem is TEnum value ? value : null;
        }

        private string CustomerName(int id)
        {
            return _crm.GetCustomers().FirstOrDefault(c => c.Id == id)?.FullName ?? $"#{id} (đã xóa)";
        }

        private string AgentName(int? id)
        {
            return id == null ? "(chưa giao)" : _crm.GetAgents().FirstOrDefault(a => a.Id == id)?.FullName ?? $"#{id}";
        }
    }
}
