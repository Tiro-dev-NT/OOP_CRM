using Crm.Core;
using Crm.Core.Models;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Menu nhân viên: danh sách, thêm, ngừng hoạt động.
    /// </summary>
    public class AgentMenu : MenuBase
    {
        /// <summary>Nhận facade qua constructor.</summary>
        public AgentMenu(CrmFacade crm) : base(crm)
        {
        }

        /// <inheritdoc />
        protected override string Title => "NHÂN VIÊN";

        /// <inheritdoc />
        protected override string[] Options => new[] { "1. Danh sách", "2. Thêm", "3. Ngừng hoạt động" };

        /// <inheritdoc />
        protected override bool Handle(int choice)
        {
            switch (choice)
            {
                case 1: PrintTable(); return true;
                case 2: Add(); return true;
                case 3: Deactivate(); return true;
                default: return false;
            }
        }

        private void PrintTable()
        {
            Console.WriteLine($"{"Id",-4}{"Họ tên",-20}{"Vai trò",-16}{"Phòng",-10}{"Đang mở",-9}{"Tối đa",-8}Hoạt động");
            foreach (Agent a in Crm.GetAgents())
            {
                // OOP: Đa hình – Role trả "Trưởng nhóm" hay "Nhân viên CSKH" tùy lớp thật của đối tượng
                Console.WriteLine($"{a.Id,-4}{InputHelper.Fit(a.FullName, 19)} {a.Role,-16}{InputHelper.Fit(a.Department, 9)} " +
                                  $"{Crm.CountOpenTickets(a.Id),-9}{a.MaxOpenTickets,-8}{(a.IsActive ? "Có" : "Không")}");
            }
        }

        private void Add()
        {
            string name = InputHelper.ReadString("Họ tên: ");
            string email = InputHelper.ReadString("Email: ");
            string phone = InputHelper.ReadString("Số điện thoại (Enter để bỏ trống): ", true);
            string department = InputHelper.ReadString("Phòng ban (Enter = CSKH): ", true);
            bool isSupervisor = InputHelper.Confirm("Là trưởng nhóm?");
            Agent agent = Crm.AddAgent(name, email, phone, department, isSupervisor);
            InputHelper.Success($"Đã thêm {agent}");
        }

        private void Deactivate()
        {
            int id = InputHelper.ReadInt("Id nhân viên cần ngừng hoạt động: ");
            Crm.DeactivateAgent(id);
            InputHelper.Success($"Đã ngừng hoạt động nhân viên #{id}");
        }
    }
}
