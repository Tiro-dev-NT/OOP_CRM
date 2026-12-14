using Crm.Core;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Tab nhân viên: danh sách kèm số ticket đang mở, thêm, ngừng hoạt động.
    /// </summary>
    public class AgentsView : UserControl, IRefreshable
    {
        private readonly CrmFacade _crm;
        private readonly DataGridView dgvAgents = UiHelper.CreateGrid("dgvAgents");

        /// <summary>Nhận facade qua constructor.</summary>
        public AgentsView(CrmFacade crm)
        {
            _crm = crm;
            Controls.Add(dgvAgents);
            Controls.Add(UiHelper.CreateToolbar(
                UiHelper.CreateButton("btnAdd", "Thêm", btnAdd_Click),
                UiHelper.CreateButton("btnDeactivate", "Ngừng hoạt động", btnDeactivate_Click)));
            RefreshData();
        }

        /// <summary>Nạp lại lưới.</summary>
        public void RefreshData()
        {
            // OOP: Đa hình – a.Role trả khác nhau cho Agent và Supervisor
            var rows = _crm.GetAgents()
                .Select(a => new { a.Id, a.FullName, a.Role, a.Department, Open = _crm.CountOpenTickets(a.Id),
                                   a.MaxOpenTickets, Active = a.IsActive ? "Có" : "Không" })
                .ToList();
            UiHelper.Bind(dgvAgents, rows, "Id", "Họ tên", "Vai trò", "Phòng", "Đang mở", "Tối đa", "Hoạt động");
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var builder = new FormBuilder("Thêm nhân viên");
            var txtName = builder.Add("Họ tên", new TextBox { Name = "txtName" });
            var txtEmail = builder.Add("Email", new TextBox { Name = "txtEmail" });
            var txtPhone = builder.Add("Điện thoại", new TextBox { Name = "txtPhone" });
            var txtDepartment = builder.Add("Phòng ban", new TextBox { Name = "txtDepartment", Text = "CSKH" });
            var chkSupervisor = builder.Add("Trưởng nhóm", new CheckBox { Name = "chkSupervisor" });
            bool saved = builder.ShowDialog(this, () => UiHelper.Try(() =>
                _crm.AddAgent(txtName.Text, txtEmail.Text, txtPhone.Text, txtDepartment.Text, chkSupervisor.Checked)));
            if (saved)
            {
                RefreshData();
            }
        }

        private void btnDeactivate_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvAgents);
            if (id != null && UiHelper.Try(() => _crm.DeactivateAgent(id.Value)))
            {
                RefreshData();
            }
        }
    }
}
