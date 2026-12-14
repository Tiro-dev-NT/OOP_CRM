using Crm.Core;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Menu chính: dẫn tới các menu con và nhật ký thay đổi.
    /// </summary>
    public class MainMenu : MenuBase
    {
        /// <summary>Nhận facade qua constructor.</summary>
        public MainMenu(CrmFacade crm) : base(crm)
        {
        }

        /// <inheritdoc />
        protected override string Title => "CRM NHÓM 22 – MENU CHÍNH";

        /// <inheritdoc />
        protected override string[] Options => new[]
        {
            "1. Khách hàng", "2. Nhân viên", "3. Ticket", "4. Báo cáo", "5. Nhật ký thay đổi"
        };

        /// <inheritdoc />
        protected override bool Handle(int choice)
        {
            try
            {
                switch (choice)
                {
                    case 1: new CustomerMenu(Crm).Run(); return true;
                    case 2: new AgentMenu(Crm).Run(); return true;
                    case 3: new TicketMenu(Crm).Run(); return true;
                    case 4: new ReportMenu(Crm).Run(); return true;
                    case 5: PrintAuditLog(); return true;
                    default: return false;
                }
            }
            catch (Exception ex)
            {
                // Lưới an toàn cuối cùng: lỗi ngoài dự kiến cũng không làm app sập
                InputHelper.Error($"Lỗi ngoài dự kiến: {ex.Message}");
                return true;
            }
        }

        private void PrintAuditLog()
        {
            var entries = Crm.GetAuditLog();
            if (entries.Count == 0)
            {
                Console.WriteLine("Chưa có thay đổi trạng thái nào trong phiên này.");
            }
            foreach (string entry in entries)
            {
                Console.WriteLine(entry);
            }
            InputHelper.Pause();
        }
    }
}
