using Crm.Core;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Tab khách hàng: tìm kiếm, danh sách, thêm, sửa, xóa, xem lịch sử.
    /// </summary>
    public class CustomersView : UserControl, IRefreshable
    {
        private readonly CrmFacade _crm;
        private readonly TextBox txtSearch = new() { Name = "txtSearch", Width = 220, PlaceholderText = "Tên, email hoặc công ty" };
        private readonly DataGridView dgvCustomers = UiHelper.CreateGrid("dgvCustomers");

        /// <summary>Nhận facade qua constructor.</summary>
        public CustomersView(CrmFacade crm)
        {
            _crm = crm;
            txtSearch.TextChanged += (s, e) => RefreshData();
            Controls.Add(dgvCustomers);
            Controls.Add(UiHelper.CreateToolbar(
                new Label { Text = "Tìm:", AutoSize = true, Margin = new Padding(3, 8, 0, 0) }, txtSearch,
                UiHelper.CreateButton("btnAdd", "Thêm", btnAdd_Click),
                UiHelper.CreateButton("btnEdit", "Sửa", btnEdit_Click),
                UiHelper.CreateButton("btnDelete", "Xóa", btnDelete_Click),
                UiHelper.CreateButton("btnHistory", "Xem lịch sử", btnHistory_Click)));
            dgvCustomers.CellDoubleClick += (s, e) => btnEdit_Click(s, e);
            RefreshData();
        }

        /// <summary>Nạp lại lưới theo từ khóa tìm kiếm.</summary>
        public void RefreshData()
        {
            var rows = _crm.SearchCustomers(txtSearch.Text)
                .Select(c => new { c.Id, c.FullName, c.Email, c.Phone, c.Tier, c.Company, Created = c.CreatedAt.ToString("dd/MM/yyyy") })
                .ToList();
            UiHelper.Bind(dgvCustomers, rows, "Id", "Họ tên", "Email", "Điện thoại", "Hạng", "Công ty", "Ngày tạo");
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (CustomerEditForm.Show(this, null, (n, m, p, t, c) => _crm.AddCustomer(n, m, p, t, c)))
            {
                RefreshData();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvCustomers);
            if (id == null)
            {
                return;
            }
            Customer customer = _crm.GetCustomer(id.Value);
            if (CustomerEditForm.Show(this, customer, (n, m, p, t, c) => _crm.UpdateCustomer(customer.Id, n, m, p, t, c)))
            {
                RefreshData();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvCustomers);
            if (id == null)
            {
                return;
            }
            string name = _crm.GetCustomer(id.Value).FullName;
            if (MessageBox.Show($"Xóa khách {name}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
                && UiHelper.Try(() => _crm.DeleteCustomer(id.Value)))
            {
                RefreshData();
            }
        }

        private void btnHistory_Click(object? sender, EventArgs e)
        {
            int? id = UiHelper.SelectedId(dgvCustomers);
            if (id == null)
            {
                return;
            }
            // OOP: Đa hình – Summary() của từng lớp con
            var lines = _crm.GetCustomerHistory(id.Value).Select(i => $"Ticket #{i.TicketId}  {i.Summary()}");
            UiHelper.ShowLines($"Lịch sử tương tác – {_crm.GetCustomer(id.Value).FullName}", lines);
        }
    }
}
