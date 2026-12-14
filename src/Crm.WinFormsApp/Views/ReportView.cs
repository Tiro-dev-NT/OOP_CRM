using Crm.Core;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Tab báo cáo: 5 báo cáo và nút Làm mới.
    /// </summary>
    public class ReportView : UserControl, IRefreshable
    {
        private const int TopCustomerCount = 3;

        private readonly CrmFacade _crm;
        private readonly Label lblAverage = new() { AutoSize = true, Font = new Font(SystemFonts.DefaultFont.FontFamily, 11f, FontStyle.Bold), Margin = new Padding(12, 8, 0, 0) };
        private readonly DataGridView dgvByState = UiHelper.CreateGrid("dgvByState");
        private readonly DataGridView dgvWorkload = UiHelper.CreateGrid("dgvWorkload");
        private readonly DataGridView dgvTopCustomers = UiHelper.CreateGrid("dgvTopCustomers");
        private readonly DataGridView dgvByChannel = UiHelper.CreateGrid("dgvByChannel");

        /// <summary>Nhận facade qua constructor.</summary>
        public ReportView(CrmFacade crm)
        {
            _crm = crm;
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grid.Controls.Add(Box("1. Số ticket theo trạng thái", dgvByState), 0, 0);
            grid.Controls.Add(Box("2. Khối lượng theo nhân viên", dgvWorkload), 1, 0);
            grid.Controls.Add(Box($"4. Top {TopCustomerCount} khách nhiều ticket nhất", dgvTopCustomers), 0, 1);
            grid.Controls.Add(Box("5. Số tương tác theo kênh", dgvByChannel), 1, 1);
            Controls.Add(grid);
            Controls.Add(UiHelper.CreateToolbar(UiHelper.CreateButton("btnRefresh", "Làm mới", (s, e) => RefreshData()), lblAverage));
            RefreshData();
        }

        /// <summary>Tính lại 5 báo cáo.</summary>
        public void RefreshData()
        {
            lblAverage.Text = $"3. Thời gian xử lý trung bình: {_crm.ReportAverageResolveHours():0.0} giờ";
            UiHelper.Bind(dgvByState, _crm.ReportByState().Select(p => new { State = p.Key, Count = p.Value }).ToList(),
                          "Trạng thái", "Số ticket");
            UiHelper.Bind(dgvWorkload, _crm.ReportWorkload().Select(r => new { r.AgentName, r.OpenCount, r.ResolvedCount }).ToList(),
                          "Nhân viên", "Đang mở", "Đã giải quyết");
            UiHelper.Bind(dgvTopCustomers, _crm.ReportTopCustomers(TopCustomerCount).Select(r => new { r.CustomerName, r.TicketCount }).ToList(),
                          "Khách hàng", "Số ticket");
            UiHelper.Bind(dgvByChannel, _crm.ReportByChannel().Select(p => new { Channel = p.Key, Count = p.Value }).ToList(),
                          "Kênh", "Số tương tác");
        }

        private static GroupBox Box(string title, Control content)
        {
            var box = new GroupBox { Text = title, Dock = DockStyle.Fill };
            box.Controls.Add(content);
            return box;
        }
    }
}
