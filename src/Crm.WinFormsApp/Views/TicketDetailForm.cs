using Crm.Core;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Chi tiết một ticket: đổi trạng thái, phân công, ghi tương tác, xem lịch sử.
    /// Nút nào không hợp với trạng thái hiện tại thì bị mờ.
    /// </summary>
    public class TicketDetailForm : Form
    {
        private readonly CrmFacade _crm;
        private readonly int _ticketId;

        private readonly Label lblInfo = new() { AutoSize = true, Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f) };
        private readonly ComboBox cboAgent = new() { Name = "cboAgent", DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly ComboBox cboSupervisor = new() { Name = "cboSupervisor", DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly TextBox txtNote = new() { Name = "txtNote", Width = 260, PlaceholderText = "Ghi chú giải quyết" };
        private readonly ComboBox cboChannel = FormBuilder.Combo("cboChannel", Enum.GetValues<InteractionChannel>().Cast<object>().ToArray());
        private readonly ComboBox cboWriter = new() { Name = "cboWriter", DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly TextBox txtContent = new() { Name = "txtContent", Width = 260, PlaceholderText = "Nội dung" };
        private readonly Label lblExtra = new() { AutoSize = true, Margin = new Padding(3, 8, 0, 0) };
        private readonly TextBox txtExtra = new() { Name = "txtExtra", Width = 160 };
        private readonly ListBox lstHistory = new() { Name = "lstHistory", Dock = DockStyle.Fill, HorizontalScrollbar = true };
        private readonly Button btnAssign;
        private readonly Button btnAutoAssign;
        private readonly Button btnReassign;
        private readonly Button btnStart;
        private readonly Button btnResolve;
        private readonly Button btnClose;
        private readonly Button btnReopen;
        private readonly Button btnAddInteraction;

        /// <summary>Mở chi tiết ticket theo Id.</summary>
        public TicketDetailForm(CrmFacade crm, int ticketId)
        {
            _crm = crm;
            _ticketId = ticketId;
            Text = $"Chi tiết ticket #{ticketId}";
            Width = 1060;
            Height = 640;
            StartPosition = FormStartPosition.CenterParent;

            btnAssign = UiHelper.CreateButton("btnAssign", "Phân công", (s, e) => Run(() => _crm.AssignTicket(_ticketId, SelectedAgentId(cboAgent))));
            btnAutoAssign = UiHelper.CreateButton("btnAutoAssign", "Tự động", (s, e) => Run(() => _crm.AutoAssignTicket(_ticketId)));
            btnReassign = UiHelper.CreateButton("btnReassign", "Phân công lại", (s, e) =>
                Run(() => _crm.ReassignTicket(_ticketId, SelectedAgentId(cboAgent), SelectedAgentId(cboSupervisor))));
            btnStart = UiHelper.CreateButton("btnStart", "Bắt đầu", (s, e) => Run(() => _crm.StartTicket(_ticketId)));
            btnResolve = UiHelper.CreateButton("btnResolve", "Giải quyết", (s, e) => Run(() => _crm.ResolveTicket(_ticketId, txtNote.Text)));
            btnClose = UiHelper.CreateButton("btnClose", "Đóng", (s, e) => Run(() => _crm.CloseTicket(_ticketId)));
            btnReopen = UiHelper.CreateButton("btnReopen", "Mở lại", (s, e) => Run(() => _crm.ReopenTicket(_ticketId)));
            btnAddInteraction = UiHelper.CreateButton("btnAddInteraction", "Ghi tương tác", btnAddInteraction_Click);
            cboChannel.SelectedIndexChanged += (s, e) => UpdateExtraLabel();

            BuildLayout();
            LoadAgents();
            UpdateExtraLabel();
            RefreshTicket();
        }

        private void BuildLayout()
        {
            var history = new GroupBox { Text = "Lịch sử tương tác", Dock = DockStyle.Fill };
            history.Controls.Add(lstHistory);
            // Dock: thêm control Fill trước, các hàng Top sau (hàng thêm sau nằm trên cùng)
            Controls.Add(history);
            Controls.Add(Row("Ghi tương tác:", cboChannel, Caption("Người ghi:"), cboWriter, txtContent, lblExtra, txtExtra, btnAddInteraction));
            Controls.Add(Row("Trạng thái:", btnStart, txtNote, btnResolve, btnClose, btnReopen));
            Controls.Add(Row("Phân công:", cboAgent, btnAssign, btnAutoAssign, Caption("Trưởng nhóm:"), cboSupervisor, btnReassign));
            var info = new Panel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
            info.Controls.Add(lblInfo);
            Controls.Add(info);
        }

        private static FlowLayoutPanel Row(string title, params Control[] controls)
        {
            var header = new Label
            {
                Text = title,
                Width = 100,
                Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold),
                Margin = new Padding(3, 8, 6, 0)
            };
            FlowLayoutPanel row = UiHelper.CreateToolbar(new Control[] { header }.Concat(controls).ToArray());
            row.WrapContents = true;
            return row;
        }

        private static Label Caption(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(12, 8, 0, 0) };
        }

        private void LoadAgents()
        {
            object[] active = _crm.GetAgents().Where(a => a.IsActive).Cast<object>().ToArray();
            cboAgent.Items.AddRange(active);
            cboWriter.Items.AddRange(active);
            // OOP: Đa hình – lọc theo CanReassign, không kiểm tra kiểu
            cboSupervisor.Items.AddRange(_crm.GetAgents().Where(a => a.IsActive && a.CanReassign).Cast<object>().ToArray());
            SelectFirst(cboAgent);
            SelectFirst(cboWriter);
            SelectFirst(cboSupervisor);
        }

        private void RefreshTicket()
        {
            SupportTicket t = _crm.GetTicket(_ticketId);
            string agent = t.AssignedAgentId == null
                ? "(chưa giao)"
                : _crm.GetAgents().FirstOrDefault(a => a.Id == t.AssignedAgentId)?.FullName ?? $"#{t.AssignedAgentId}";
            string customer = _crm.GetCustomers().FirstOrDefault(c => c.Id == t.CustomerId)?.FullName ?? "(đã xóa)";
            lblInfo.Text = $"{t}\nKhách: {customer}    Phụ trách: {agent}    Tạo lúc: {t.CreatedAt:dd/MM/yyyy HH:mm}\n" +
                           $"Mô tả: {t.Description}" +
                           (t.ResolvedAt != null ? $"\nGiải quyết lúc {t.ResolvedAt:dd/MM/yyyy HH:mm}: {t.ResolutionNote}" : "");

            lstHistory.Items.Clear();
            // OOP: Iterator + Đa hình – duyệt InteractionHistory, mỗi phần tử tự in Summary()
            foreach (Interaction interaction in t.History)
            {
                lstHistory.Items.Add(interaction.Summary());
            }
            UpdateButtons(t);
        }

        private void UpdateButtons(SupportTicket t)
        {
            bool assignable = t.State == TicketState.Open || t.State == TicketState.InProgress;
            bool assigned = t.AssignedAgentId != null;
            btnAssign.Enabled = assignable && !assigned;
            btnAutoAssign.Enabled = assignable && !assigned;
            btnReassign.Enabled = assignable && assigned && cboSupervisor.Items.Count > 0;
            btnStart.Enabled = t.State == TicketState.Open && assigned;
            btnResolve.Enabled = t.State == TicketState.InProgress;
            txtNote.Enabled = t.State == TicketState.InProgress;
            btnClose.Enabled = t.State == TicketState.Resolved;
            btnReopen.Enabled = t.State == TicketState.Resolved;
            btnAddInteraction.Enabled = t.State != TicketState.Closed;
        }

        private void btnAddInteraction_Click(object? sender, EventArgs e)
        {
            bool saved = UiHelper.Try(() => _crm.AddInteraction(_ticketId, (InteractionChannel)cboChannel.SelectedItem!,
                                                                 SelectedAgentId(cboWriter), txtContent.Text, txtExtra.Text));
            if (saved)
            {
                txtContent.Clear();
                txtExtra.Clear();
                RefreshTicket();
            }
        }

        private void UpdateExtraLabel()
        {
            lblExtra.Text = cboChannel.SelectedItem switch
            {
                InteractionChannel.Phone => "Số phút:",
                InteractionChannel.Email => "Tiêu đề:",
                _ => "Số tin nhắn:"
            };
        }

        private void Run(Action action)
        {
            if (UiHelper.Try(action))
            {
                RefreshTicket();
            }
        }

        private static int SelectedAgentId(ComboBox combo)
        {
            if (combo.SelectedItem is not Agent agent)
            {
                throw new Crm.Core.Exceptions.ValidationException("Hãy chọn nhân viên");
            }
            return agent.Id;
        }

        private static void SelectFirst(ComboBox combo)
        {
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }
    }
}
